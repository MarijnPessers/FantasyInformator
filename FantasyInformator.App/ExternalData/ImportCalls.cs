using FantasyInformator.App.Resources;

namespace FantasyInformator.App.ExternalData;

/// <summary>
/// The import calls, each one below the calls it depends on.
/// </summary>
public static class ImportCalls
{
    private const string SleeperServices = "FantasyInformator.Service.Sleeper.Services";

    private const string NflverseServices = "FantasyInformator.Service.Nflverse.Services";

    public static ImportCall Players { get; } = new()
    {
        CallerName = $"{SleeperServices}.PlayerService.GetPlayersAsync",
        DataName = Texts.ImportDataNamePlayers,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/players/nfl",
        Tables = ["Players", "PlayerPositions", "Positions"],
    };

    public static ImportCall FocusOwner { get; } = new()
    {
        CallerName = $"{SleeperServices}.FantasyTeamService.GetUserAsync",
        DataName = Texts.ImportDataNameFocusOwner,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/user/<username>",
        Tables = ["Owners"],
    };

    public static ImportCall Games { get; } = new()
    {
        CallerName = $"{SleeperServices}.NflService.GetScheduleAsync",
        DataName = Texts.ImportDataNameGames,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.com/schedule/nfl/regular/<season>",
        Tables = ["Games", "Seasons", "NflTeams"],
    };

    public static ImportCall KickoffTimes { get; } = new()
    {
        CallerName = $"{NflverseServices}.NflScheduleService.GetScheduleAsync",
        DataName = Texts.ImportDataNameKickoffTimes,
        Source = Texts.ImportSourceNflverse,
        ApiCallExample = "GET https://raw.githubusercontent.com/nflverse/nfldata/master/data/games.csv",
        Tables = ["Games"],
        Dependencies = [Games],
    };

    public static ImportCall Leagues { get; } = new()
    {
        CallerName = $"{SleeperServices}.LeagueService.GetLeaguesOfUserAsync",
        DataName = Texts.ImportDataNameLeagues,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/user/<user_id>/leagues/nfl/<season>",
        Tables = ["Leagues", "LeagueInstances", "LeagueSlots", "Seasons"],
        Dependencies = [FocusOwner],
    };

    public static ImportCall PreviousLeagues { get; } = new()
    {
        CallerName = $"{SleeperServices}.LeagueService.GetLeagueAsync",
        DataName = Texts.ImportDataNamePreviousLeagues,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/league/<league_id>",
        Tables = ["Leagues", "LeagueInstances", "LeagueSlots", "Seasons"],
        Dependencies = [Leagues],
        IsMadePerLeagueInstance = true,
    };

    public static ImportCall LeagueUsers { get; } = new()
    {
        CallerName = $"{SleeperServices}.FantasyTeamService.GetLeagueUsersAsync",
        DataName = Texts.ImportDataNameLeagueUsers,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/league/<league_id>/users",
        Tables = ["Owners"],
        Dependencies = [Leagues],
        IsMadePerLeagueInstance = true,
    };

    public static ImportCall FantasyTeams { get; } = new()
    {
        CallerName = $"{SleeperServices}.FantasyTeamService.GetRostersAsync",
        DataName = Texts.ImportDataNameFantasyTeams,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/league/<league_id>/rosters",
        Tables = ["FantasyTeams", "RosteredPlayers"],
        Dependencies = [Players, Leagues, LeagueUsers],
        IsMadePerLeagueInstance = true,
    };

    public static ImportCall GameAppearances { get; } = new()
    {
        CallerName = $"{SleeperServices}.PlayerService.GetWeekStatsAsync",
        DataName = Texts.ImportDataNameGameAppearances,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample =
            "GET https://api.sleeper.com/stats/nfl/<season>/<week>?season_type=regular&position[]=<position>",
        Tables = ["GameAppearances"],
        Dependencies = [Players, Games],
    };

    public static ImportCall FantasyScores { get; } = new()
    {
        CallerName = $"{SleeperServices}.ScoringService.GetMatchupsAsync",
        DataName = Texts.ImportDataNameFantasyScores,
        Source = Texts.ImportSourceSleeper,
        ApiCallExample = "GET https://api.sleeper.app/v1/league/<league_id>/matchups/<week>",
        Tables = ["FantasyScores"],
        Dependencies = [Leagues, GameAppearances],
        IsMadePerLeagueInstance = true,
    };

    public static IReadOnlyList<ImportCall> All { get; } =
    [
        Players,
        FocusOwner,
        Games,
        KickoffTimes,
        Leagues,
        PreviousLeagues,
        LeagueUsers,
        FantasyTeams,
        GameAppearances,
        FantasyScores,
    ];
}
