using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets owners, fantasy teams and rostered players from Sleeper.
/// </summary>
public interface IFantasyTeamService
{
    /// <summary>
    /// Gets the user with <paramref name="username"/> as an <see cref="Owner"/>, none when nobody has that username, or
    /// null when that fails.
    /// </summary>
    Task<ImportedData<Owner>?> GetUserAsync(string username, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetUserAsync(string, CancellationToken)"/>
    Task<ImportedData<Owner>?> GetUserAsync(string username) =>
        GetUserAsync(username, CancellationToken.None);

    /// <summary>
    /// Gets the users of the league with <paramref name="leagueId"/>, the owners of its teams, or null when that fails.
    /// </summary>
    Task<ImportedData<Owner>?> GetLeagueUsersAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeagueUsersAsync(string, CancellationToken)"/>
    Task<ImportedData<Owner>?> GetLeagueUsersAsync(string leagueId) =>
        GetLeagueUsersAsync(leagueId, CancellationToken.None);

    /// <summary>
    /// Gets all fantasy teams in the league with <paramref name="leagueId"/>, each with its rostered players, or null
    /// when that fails.
    /// </summary>
    Task<ImportedData<FantasyTeam>?> GetRostersAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetRostersAsync(string, CancellationToken)"/>
    Task<ImportedData<FantasyTeam>?> GetRostersAsync(string leagueId) =>
        GetRostersAsync(leagueId, CancellationToken.None);
}

/// <summary>
/// Gets owners and fantasy teams.
/// </summary>
internal class FantasyTeamService(IHttpClientFactory httpClientFactory, INoticeBoard noticeBoard)
    : ExternalDataService(noticeBoard), IFantasyTeamService
{
    /// <inheritdoc/>
    public Task<ImportedData<Owner>?> GetUserAsync(string username, CancellationToken cancellationToken) =>
        GetDataAsync(
            token => GetSleeperUserTextAsync(username, token),
            SleeperJson.ConvertToExternalModel<SleeperModels.User>,
            MapUser,
            string.Empty,
            cancellationToken);

    /// <inheritdoc/>
    public Task<ImportedData<Owner>?> GetLeagueUsersAsync(string leagueId, CancellationToken cancellationToken) =>
        GetDataAsync(
            token => GetSleeperLeagueUsersTextAsync(leagueId, token),
            SleeperJson.ConvertToExternalModels<SleeperModels.LeagueUser>,
            MapLeagueUsers,
            leagueId,
            cancellationToken);

    /// <inheritdoc/>
    public async Task<ImportedData<FantasyTeam>?> GetRostersAsync(
        string leagueId,
        CancellationToken cancellationToken)
    {
        var leagueUsers = await GetDataAsync(
            token => GetSleeperLeagueUsersTextAsync(leagueId, token),
            SleeperJson.ConvertToExternalModels<SleeperModels.LeagueUser>,
            externalLeagueUsers => externalLeagueUsers,
            leagueId,
            cancellationToken);

        if (leagueUsers is null)
        {
            return null;
        }

        var leagues = await GetDataAsync(
            token => httpClientFactory.GetSleeperLeagueTextAsync(leagueId, token),
            SleeperJson.ConvertToExternalModel<SleeperModels.League>,
            externalLeagues => externalLeagues,
            leagueId,
            cancellationToken);

        return leagues switch
        {
            null => null,
            { Data: [var league] } when leagueUsers.Data.Count > 0 => await GetDataAsync(
                token => GetSleeperRostersTextAsync(leagueId, token),
                SleeperJson.ConvertToExternalModels<SleeperModels.Roster>,
                rosters => MapFantasyTeams(rosters, leagueUsers.Data, league.RosterPositions),
                leagueId,
                cancellationToken),
            _ => new([], leagues.Timestamp, leagues.CallerName) { LeagueInstanceExternalId = leagueId },
        };
    }

    /// <summary>
    /// Returns the answer text of the user call.
    /// </summary>
    private Task<string> GetSleeperUserTextAsync(string username, CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync($"user/{Uri.EscapeDataString(username)}", cancellationToken);

    /// <summary>
    /// Maps the user to an owner.
    /// </summary>
    private static IReadOnlyList<Owner> MapUser(IReadOnlyList<SleeperModels.User> users) =>
        [.. users.Map()];

    /// <summary>
    /// Returns the answer text of the league users call.
    /// </summary>
    private Task<string> GetSleeperLeagueUsersTextAsync(string leagueId, CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync($"league/{leagueId}/users", cancellationToken);

    /// <summary>
    /// Maps the league users to owners.
    /// </summary>
    private static IReadOnlyList<Owner> MapLeagueUsers(IReadOnlyList<SleeperModels.LeagueUser> leagueUsers) =>
        [.. leagueUsers.Map()];

    /// <summary>
    /// Returns the answer text of the rosters call.
    /// </summary>
    private Task<string> GetSleeperRostersTextAsync(string leagueId, CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync($"league/{leagueId}/rosters", cancellationToken);

    /// <summary>
    /// Maps the rosters to fantasy teams with their team name and rostered players.
    /// </summary>
    private static IReadOnlyList<FantasyTeam> MapFantasyTeams(
        IReadOnlyList<SleeperModels.Roster> rosters,
        IReadOnlyList<SleeperModels.LeagueUser> leagueUsers,
        IReadOnlyList<string> rosterPositions) =>
        [.. rosters.Select(roster =>
        {
            var fantasyTeam = (roster, FindLeagueUser(roster, leagueUsers)).Map();

            return new FantasyTeam
            {
                ExternalId = fantasyTeam.ExternalId,
                Owner = fantasyTeam.Owner,
                Name = fantasyTeam.Name,
                RosteredPlayers = MapRosteredPlayers(roster, rosterPositions),
            };
        })];

    /// <summary>
    /// Returns the league user who owns a roster, or null when nobody does.
    /// </summary>
    private static SleeperModels.LeagueUser? FindLeagueUser(
        SleeperModels.Roster roster,
        IReadOnlyList<SleeperModels.LeagueUser> leagueUsers) =>
        leagueUsers.FirstOrDefault(leagueUser => leagueUser.UserId == roster.OwnerId);

    /// <summary>
    /// Maps the players of a roster to rostered players with their slot.
    /// </summary>
    private static List<RosteredPlayer> MapRosteredPlayers(
        SleeperModels.Roster roster,
        IReadOnlyList<string> rosterPositions) =>
        (roster, rosterPositions).Map();
}
