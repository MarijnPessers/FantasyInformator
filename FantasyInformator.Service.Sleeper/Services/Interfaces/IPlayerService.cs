using FantasyInformator.Domain.Players;

namespace FantasyInformator.Service.Sleeper.Services.Interfaces;

/// <summary>
/// Gets players with their player positions, and game appearances, from Sleeper, with links that hold only their key.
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

    /// <summary>
    /// Gets which players with one of <paramref name="positions"/> played in which game in <paramref name="week"/> of
    /// <paramref name="season"/>, through an unofficial call, so it can change or be blocked.
    /// </summary>
    Task<IReadOnlyList<GameAppearance>> GetWeekStatsAsync(
        int season,
        int week,
        IReadOnlyCollection<string> positions,
        CancellationToken cancellationToken);

    /// <inheritdoc cref="GetWeekStatsAsync(int, int, IReadOnlyCollection{string}, CancellationToken)"/>
    Task<IReadOnlyList<GameAppearance>> GetWeekStatsAsync(
        int season,
        int week,
        IReadOnlyCollection<string> positions) =>
        GetWeekStatsAsync(season, week, positions, CancellationToken.None);
}
