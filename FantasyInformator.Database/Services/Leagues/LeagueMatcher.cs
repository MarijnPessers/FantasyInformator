using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Database.Services.Leagues;

/// <summary>
/// Finds the league of each imported league instance.
/// </summary>
internal static class LeagueMatcher
{
    /// <summary>
    /// Gives each imported league instance its existing league; one without an existing league keeps its own.
    /// </summary>
    public static void SetLeagues(
        IEnumerable<LeagueInstance> importedLeagueInstances,
        IReadOnlyList<LeagueInstance> existingLeagueInstances,
        IReadOnlyList<League> existingLeagues)
    {
        foreach (var importedLeagueInstance in importedLeagueInstances)
        {
            importedLeagueInstance.League =
                FindLeague(importedLeagueInstance, existingLeagueInstances, existingLeagues)
                ?? importedLeagueInstance.League;
        }
    }

    /// <summary>
    /// Returns the league of the existing league instance of the season before or after, or null when there is none.
    /// </summary>
    private static League? FindLeague(
        LeagueInstance importedLeagueInstance,
        IReadOnlyList<LeagueInstance> existingLeagueInstances,
        IReadOnlyList<League> existingLeagues)
    {
        var existingLeagueInstance =
            FindPreviousLeagueInstance(importedLeagueInstance, existingLeagueInstances)
            ?? FindNextLeagueInstance(importedLeagueInstance, existingLeagueInstances);

        return existingLeagues.FirstOrDefault(league => league.Id == existingLeagueInstance?.LeagueId);
    }

    /// <summary>
    /// Returns the existing league instance of the season before, or null when there is none.
    /// </summary>
    private static LeagueInstance? FindPreviousLeagueInstance(
        LeagueInstance importedLeagueInstance,
        IReadOnlyList<LeagueInstance> existingLeagueInstances) =>
        existingLeagueInstances.FirstOrDefault(existingLeagueInstance =>
            existingLeagueInstance.ExternalId == importedLeagueInstance.PreviousExternalId);

    /// <summary>
    /// Returns the existing league instance of the season after, or null when there is none, so an earlier season can
    /// be imported later.
    /// </summary>
    private static LeagueInstance? FindNextLeagueInstance(
        LeagueInstance importedLeagueInstance,
        IReadOnlyList<LeagueInstance> existingLeagueInstances) =>
        existingLeagueInstances.FirstOrDefault(existingLeagueInstance =>
            existingLeagueInstance.PreviousExternalId == importedLeagueInstance.ExternalId);
}
