using FantasyInformator.Domain.Scoring;

namespace FantasyInformator.Service.Sleeper.Services;

#warning IScoringService has no implementation yet.

/// <summary>
/// Gets fantasy scores from Sleeper.
/// </summary>
public interface IScoringService
{
    /// <summary>
    /// Gets the points of all players of the league with <paramref name="leagueId"/> in <paramref name="week"/>,
    /// scored with the scoring of that league.
    /// </summary>
    Task<IReadOnlyList<FantasyScore>> GetMatchupsAsync(string leagueId, int week, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetMatchupsAsync(string, int, CancellationToken)"/>
    Task<IReadOnlyList<FantasyScore>> GetMatchupsAsync(string leagueId, int week) =>
        GetMatchupsAsync(leagueId, week, CancellationToken.None);
}
