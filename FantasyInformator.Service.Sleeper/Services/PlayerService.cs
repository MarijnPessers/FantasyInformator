using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Service.Sleeper.Services.Interfaces;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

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
    [LimitedCall]
    public async Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(
        CancellationToken cancellationToken)
    {
        var sleeperPlayers = await GetDataAsync(GetSleeperPlayersAsync, cancellationToken);

        return sleeperPlayers is { } result ? (MapPlayers(result.Data), result.Timestamp) : null;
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
