using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets players with their player positions from Sleeper, with links that hold only their key.
/// </summary>
public interface IPlayerService
{
    /// <summary>
    /// Gets every NFL player, which Sleeper allows once a day at most, with the time of the data, or null when that
    /// fails.
    /// </summary>
    Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetPlayersAsync(CancellationToken)"/>
    Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync() =>
        GetPlayersAsync(CancellationToken.None);
}

/// <summary>
/// Gets players from Sleeper.
/// </summary>
internal class PlayerService(
    IHttpClientFactory httpClientFactory,
    IOptions<SharedSettings> sharedSettings,
    ILimitedCallRegister limitedCallRegister,
    ITextFileWriter textFileWriter,
    INoticeBoard noticeBoard)
    : LimitedCallService(sharedSettings, limitedCallRegister, textFileWriter, noticeBoard), IPlayerService
{
    /// <inheritdoc/>
    [LimitedCall(86_400_000)]
    public async Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(
        CancellationToken cancellationToken)
    {
        var sleeperPlayers = await GetDataAsync(GetSleeperPlayersAsync, cancellationToken);

        return Map(sleeperPlayers, MapPlayers);
    }

    /// <summary>
    /// Makes the players call and returns the players as Sleeper gives them, per player ID.
    /// </summary>
    private Task<Dictionary<string, SleeperModels.Player>?> GetSleeperPlayersAsync(
        CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperJsonAsync<Dictionary<string, SleeperModels.Player>>(
            "players/nfl",
            cancellationToken);

    /// <summary>
    /// Maps the players of Sleeper to players, or returns no players when Sleeper gave none.
    /// </summary>
    private static IReadOnlyList<Player> MapPlayers(Dictionary<string, SleeperModels.Player>? players)
    {
        if (players is null)
        {
            return [];
        }

        var playersWithPlayerId = players.Select(player => (PlayerId: player.Key, Player: player.Value));
        playersWithPlayerId.Map(out var mappedPlayers);

        return [.. mappedPlayers];
    }
}
