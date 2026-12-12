using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

#warning IFantasyTeamService has no implementation yet.

/// <summary>
/// Gets owners, fantasy teams and rostered players from Sleeper.
/// </summary>
public interface IFantasyTeamService
{
    /// <summary>
    /// Gets the user with <paramref name="username"/> as an <see cref="Owner"/>.
    /// </summary>
    Task<Owner> GetUserAsync(string username, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetUserAsync(string, CancellationToken)"/>
    Task<Owner> GetUserAsync(string username) =>
        GetUserAsync(username, CancellationToken.None);

    /// <summary>
    /// Gets the users of the league with <paramref name="leagueId"/>, the owners of its teams.
    /// </summary>
    internal Task<IReadOnlyList<LeagueUser>> GetLeagueUsersAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeagueUsersAsync(string, CancellationToken)"/>
    internal Task<IReadOnlyList<LeagueUser>> GetLeagueUsersAsync(string leagueId) =>
        GetLeagueUsersAsync(leagueId, CancellationToken.None);

    /// <summary>
    /// Gets the rosters of all teams in the league with <paramref name="leagueId"/>, in one call.
    /// </summary>
    internal Task<IReadOnlyList<Roster>> GetRostersAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetRostersAsync(string, CancellationToken)"/>
    internal Task<IReadOnlyList<Roster>> GetRostersAsync(string leagueId) =>
        GetRostersAsync(leagueId, CancellationToken.None);
}
