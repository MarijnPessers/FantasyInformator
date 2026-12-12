using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Service.Sleeper.Services;

#warning INflService has no implementation yet.

/// <summary>
/// Gets seasons, NFL teams and games from Sleeper.
/// </summary>
public interface INflService
{
    /// <summary>
    /// Gets the current season and week.
    /// </summary>
    Task<Season> GetStateAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetStateAsync(CancellationToken)"/>
    Task<Season> GetStateAsync() =>
        GetStateAsync(CancellationToken.None);

    /// <summary>
    /// Gets the regular season games of <paramref name="season"/> through an unofficial call, so it can change or be
    /// blocked.
    /// </summary>
    Task<IReadOnlyList<Game>> GetScheduleAsync(int season, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetScheduleAsync(int, CancellationToken)"/>
    Task<IReadOnlyList<Game>> GetScheduleAsync(int season) =>
        GetScheduleAsync(season, CancellationToken.None);
}
