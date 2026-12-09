using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Domain.Scoring;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers.Support;

/// <summary>
/// The mapper of each input, a Sleeper model or a tuple of Sleeper models, with the model it copies into.
/// </summary>
internal static class SleeperMapLookup
{
    public static OneWayMapper<SleeperModels.User, Owner> OwnerFromUser { get; } = new OwnerFromUserMapper();

    public static OneWayMapper<SleeperModels.LeagueUser, Owner> OwnerFromLeagueUser { get; } =
        new OwnerFromLeagueUserMapper();

    public static OneWayMapper<
        (SleeperModels.Roster Roster, SleeperModels.LeagueUser? LeagueUser),
        FantasyTeam> FantasyTeam
    { get; } = new FantasyTeamMapper();

    public static OneWayMapper<
        (SleeperModels.Roster Roster, IReadOnlyList<string> RosterPositions),
        List<RosteredPlayer>> RosteredPlayers
    { get; } = new RosteredPlayersMapper();

    public static OneWayMapper<SleeperModels.League, League> League { get; } = new LeagueMapper();

    public static OneWayMapper<SleeperModels.League, LeagueInstance> LeagueInstance { get; } =
        new LeagueInstanceMapper();

    public static OneWayMapper<SleeperModels.League, List<LeagueSlot>> LeagueSlots { get; } = new LeagueSlotsMapper();

    public static OneWayMapper<SleeperModels.State, Season> Season { get; } = new SeasonMapper();

    public static OneWayMapper<SleeperModels.Game, Game> Game { get; } = new GameMapper();

    public static OneWayMapper<(string PlayerId, SleeperModels.Player Player), Player> Player { get; } =
        new PlayerMapper();

    public static OneWayMapper<SleeperModels.Player, List<PlayerPosition>> PlayerPositions { get; } =
        new PlayerPositionsMapper();

    public static OneWayMapper<
        (SleeperModels.StatLine StatLine, SleeperModels.Game Game),
        GameAppearance> GameAppearance
    { get; } = new GameAppearanceMapper();

    public static OneWayMapper<SleeperModels.Matchup, List<FantasyScore>> FantasyScores { get; } =
        new FantasyScoresMapper();
}
