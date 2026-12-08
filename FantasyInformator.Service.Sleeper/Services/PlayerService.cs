using FantasyInformator.Domain.Players;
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
    IOptions<SharedSettings> sharedSettings,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard)
    : LimitedCallService(sharedSettings, limitedCallRegister, noticeBoard), IPlayerService
{
    /// <inheritdoc/>
    public Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(
        CancellationToken cancellationToken) =>
        GetDataAsync(
            GetSleeperPlayersAsync,
            MapPlayers,
            cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<GameAppearance>> GetWeekStatsAsync(
        int season,
        int week,
        IReadOnlyCollection<string> positions,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    private static Task<IReadOnlyList<SleeperModels.Player>> GetSleeperPlayersAsync(
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("Step 12: the external call.");

    private static IReadOnlyList<Player> MapPlayers(IReadOnlyList<SleeperModels.Player> players)
    {
        players.Map(out IEnumerable<Player> mappedPlayers);

        return [.. mappedPlayers];
    }
}
