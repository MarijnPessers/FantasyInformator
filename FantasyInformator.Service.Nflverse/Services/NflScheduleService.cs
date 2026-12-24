using FantasyInformator.Domain.Nfl;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Service.Nflverse.Services;

#warning INflScheduleService has no implementation yet.

/// <summary>
/// Gets the kickoff times that Sleeper doesn't give, for <see cref="Game.KickoffUtc"/>.
/// </summary>
public interface INflScheduleService
{
    /// <summary>
    /// Gets the games of <paramref name="season"/>, played and still to play, or null when that fails.
    /// </summary>
    Task<ImportedData<Game>?> GetScheduleAsync(int season, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetScheduleAsync(int, CancellationToken)"/>
    Task<ImportedData<Game>?> GetScheduleAsync(int season) =>
        GetScheduleAsync(season, CancellationToken.None);
}
