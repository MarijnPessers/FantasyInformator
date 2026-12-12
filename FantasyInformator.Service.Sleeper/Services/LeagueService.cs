using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Service.Sleeper.Services;

#warning ILeagueService has no implementation yet.

/// <summary>
/// Gets leagues from Sleeper as league instances, each with its league, a season that holds only the year, and its
/// league slots.
/// </summary>
public interface ILeagueService
{
    /// <summary>
    /// Gets the leagues <paramref name="userId"/> plays in during <paramref name="season"/>.
    /// </summary>
    Task<IReadOnlyList<LeagueInstance>> GetLeaguesOfUserAsync(
        string userId,
        int season,
        CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeaguesOfUserAsync(string, int, CancellationToken)"/>
    Task<IReadOnlyList<LeagueInstance>> GetLeaguesOfUserAsync(string userId, int season) =>
        GetLeaguesOfUserAsync(userId, season, CancellationToken.None);

    /// <summary>
    /// Gets the league with <paramref name="leagueId"/>.
    /// </summary>
    Task<LeagueInstance> GetLeagueAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeagueAsync(string, CancellationToken)"/>
    Task<LeagueInstance> GetLeagueAsync(string leagueId) =>
        GetLeagueAsync(leagueId, CancellationToken.None);
}
