using System.Text.Json;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets players with their player positions from Sleeper, with navigation properties that hold only their key.
/// </summary>
public interface IPlayerService
{
    /// <summary>
    /// Gets every NFL player, which Sleeper allows once a day at most, with the time of the data and the caller name of
    /// the players call, or null when that fails.
    /// </summary>
    Task<ImportedData<Player>?> GetPlayersAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetPlayersAsync(CancellationToken)"/>
    Task<ImportedData<Player>?> GetPlayersAsync() =>
        GetPlayersAsync(CancellationToken.None);

    /// <summary>
    /// Deletes the data file of a limited call and, when that worked, removes the call from those with unsaved data.
    /// </summary>
    /// <param name="callerName">The caller name of the limited call; <see langword="null"/> when it is no limited call,
    /// so there is nothing to delete.</param>
    void CleanUpLimitedCallData(string? callerName);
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
    public Task<ImportedData<Player>?> GetPlayersAsync(CancellationToken cancellationToken) =>
        GetDataAsync(
            GetSleeperPlayersTextAsync,
            ConvertPlayers,
            MapPlayers,
            cancellationToken);

    /// <summary>
    /// Returns the answer text of the players call, unchanged.
    /// </summary>
    private Task<string> GetSleeperPlayersTextAsync(CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync("players/nfl", cancellationToken);

    /// <summary>
    /// Converts the players call's answer text to Sleeper players with their player ID.
    /// </summary>
    private static IReadOnlyList<(string PlayerId, SleeperModels.Player Player)> ConvertPlayers(string playersText) =>
        JsonSerializer.Deserialize<Dictionary<string, SleeperModels.Player>>(playersText, SleeperJson.SerializerOptions)
            is { } players
            ? [.. players.Select(player => (PlayerId: player.Key, Player: player.Value))]
            : [];

    /// <summary>
    /// Maps Sleeper players with their player ID to players.
    /// </summary>
    private static IReadOnlyList<Player> MapPlayers(
        IReadOnlyList<(string PlayerId, SleeperModels.Player Player)> playersWithPlayerId)
    {
        var mappedPlayers = playersWithPlayerId.Map();

        return [.. mappedPlayers];
    }
}
