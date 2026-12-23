using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Service.Sleeper.Services;

#warning INflService has no implementation yet.

/// <summary>
/// Gets the current season and week from Sleeper.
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
}
