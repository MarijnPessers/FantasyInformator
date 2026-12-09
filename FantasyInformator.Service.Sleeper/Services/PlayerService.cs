using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Service.Sleeper.Services.Interfaces;
using FantasyInformator.Shared.ExternalData;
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
    INoticeBoard noticeBoard)
    : LimitedCallService(sharedSettings, limitedCallRegister, noticeBoard), IPlayerService
{
    /// <inheritdoc/>
    [LimitedCall]
    public Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(
        CancellationToken cancellationToken) =>
        GetDataAsync(
            GetSleeperPlayersAsync,
            cancellationToken);

    /// <summary>
    /// Makes the players call and maps its players.
    /// </summary>
    private async Task<IReadOnlyList<Player>> GetSleeperPlayersAsync(
        CancellationToken cancellationToken)
    {
        var players = await httpClientFactory.GetSleeperJsonAsync<Dictionary<string, SleeperModels.Player>>(
            "players/nfl",
            cancellationToken);

        if (players is null)
        {
            return [];
        }

        var playersWithPlayerId = players.Select(player => (PlayerId: player.Key, Player: player.Value));
        playersWithPlayerId.Map(out var mappedPlayers);

        return [.. mappedPlayers];
    }
}
