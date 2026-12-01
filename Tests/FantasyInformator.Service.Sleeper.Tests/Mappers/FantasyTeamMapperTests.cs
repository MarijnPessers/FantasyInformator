using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="FantasyTeamMapper"/>.
/// </summary>
[TestClass]
public class FantasyTeamMapperTests
{
    private const string QuarterbackCode = "QB";
    private const string FlexCode = "FLEX";
    private const string BenchCode = "BN";
    private const string InjuredReserveCode = "IR";
    private const string TaxiCode = "TAX";

    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the user id and display name of a user are copied into the owner.
    /// </summary>
    [TestMethod]
    public void ToOwner_ShouldMapExternalIdAndName_WhenUserIsGiven()
    {
        var user = _fixture.Create<SleeperModels.User>();

        var result = FantasyTeamMapper.ToOwner(user);

        Assert.AreEqual(user.UserId, result.ExternalId);
        Assert.AreEqual(user.DisplayName, result.Name);
    }

    /// <summary>
    /// Checks that the user id and display name of a league user are copied into the owner.
    /// </summary>
    [TestMethod]
    public void ToOwner_ShouldMapExternalIdAndName_WhenLeagueUserIsGiven()
    {
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();

        var result = FantasyTeamMapper.ToOwner(leagueUser);

        Assert.AreEqual(leagueUser.UserId, result.ExternalId);
        Assert.AreEqual(leagueUser.DisplayName, result.Name);
    }

    /// <summary>
    /// Checks that a user with an empty user id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToOwner_ShouldThrow_WhenUserIdIsEmpty()
    {
        var user = _fixture.Create<SleeperModels.User>();
        user.UserId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => FantasyTeamMapper.ToOwner(user));
    }

    /// <summary>
    /// Checks that a league user with an empty user id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToOwner_ShouldThrow_WhenLeagueUserIdIsEmpty()
    {
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();
        leagueUser.UserId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => FantasyTeamMapper.ToOwner(leagueUser));
    }

    /// <summary>
    /// Checks that roster id 7 becomes the external id "7", and that the owner id and the team name of the league
    /// user are copied.
    /// </summary>
    [TestMethod]
    public void ToFantasyTeam_ShouldMapExternalIdOwnerAndTeamName_WhenRosterAndLeagueUserAreGiven()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.RosterId = 7;
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();

        var result = FantasyTeamMapper.ToFantasyTeam(roster, leagueUser);

        Assert.AreEqual("7", result.ExternalId);
        Assert.AreEqual(roster.OwnerId, result.Owner!.ExternalId);
        Assert.AreEqual(leagueUser.Metadata.TeamName, result.Name);
    }

    /// <summary>
    /// Checks that a roster without an owner or a league user gives no owner and an empty name.
    /// </summary>
    [TestMethod]
    public void ToFantasyTeam_ShouldLeaveOwnerNullAndNameEmpty_WhenThereIsNoOwnerAndNoLeagueUser()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.OwnerId = null;

        var result = FantasyTeamMapper.ToFantasyTeam(roster, null);

        Assert.IsNull(result.Owner);
        Assert.AreEqual(string.Empty, result.Name);
    }

    /// <summary>
    /// Checks that a league user without a team name gives an empty name.
    /// </summary>
    [TestMethod]
    public void ToFantasyTeam_ShouldLeaveNameEmpty_WhenLeagueUserHasNoTeamName()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();
        leagueUser.Metadata.TeamName = null;

        var result = FantasyTeamMapper.ToFantasyTeam(roster, leagueUser);

        Assert.AreEqual(string.Empty, result.Name);
    }

    /// <summary>
    /// Checks that an empty owner id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToFantasyTeam_ShouldThrow_WhenOwnerIdIsEmpty()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.OwnerId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => FantasyTeamMapper.ToFantasyTeam(roster, null));
    }

    /// <summary>
    /// Checks that the starters get QB and FLEX in order, the reserve gets IR, the taxi gets TAX, and the rest gets BN.
    /// </summary>
    [TestMethod]
    public void ToRosteredPlayers_ShouldGiveEachPlayerTheirSlot_WhenRosterIsGiven()
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(5)];
        var roster = new SleeperModels.Roster
        {
            Players = playerIds,
            Starters = [playerIds[0], playerIds[1]],
            Reserve = [playerIds[2]],
            Taxi = [playerIds[3]],
        };
        List<string> rosterPositions = [QuarterbackCode, FlexCode, BenchCode, BenchCode];

        var result = FantasyTeamMapper.ToRosteredPlayers(roster, rosterPositions);

        var slotCodeByPlayer = result.ToDictionary(
            r => r.Player!.ExternalId,
            r => r.Slot!.ExternalId);
        Assert.AreEqual(QuarterbackCode, slotCodeByPlayer[playerIds[0]]);
        Assert.AreEqual(FlexCode, slotCodeByPlayer[playerIds[1]]);
        Assert.AreEqual(InjuredReserveCode, slotCodeByPlayer[playerIds[2]]);
        Assert.AreEqual(TaxiCode, slotCodeByPlayer[playerIds[3]]);
        Assert.AreEqual(BenchCode, slotCodeByPlayer[playerIds[4]]);
    }

    /// <summary>
    /// Checks that two starters with one starting slot throw an <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [TestMethod]
    public void ToRosteredPlayers_ShouldThrow_WhenThereAreMoreStartersThanStartingSlots()
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(2)];
        var roster = new SleeperModels.Roster { Players = playerIds, Starters = playerIds };
        List<string> rosterPositions = [QuarterbackCode, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => FantasyTeamMapper.ToRosteredPlayers(roster, rosterPositions));
    }

    /// <summary>
    /// Checks that an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToRosteredPlayers_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var roster = new SleeperModels.Roster { Players = [string.Empty] };
        List<string> rosterPositions = [QuarterbackCode, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentException>(
            () => FantasyTeamMapper.ToRosteredPlayers(roster, rosterPositions));
    }

    /// <summary>
    /// Checks that an empty slot code in the roster positions throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToRosteredPlayers_ShouldThrow_WhenSlotCodeIsEmpty()
    {
        var roster = new SleeperModels.Roster { Players = [_fixture.Create<string>()] };
        List<string> rosterPositions = [string.Empty, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentException>(
            () => FantasyTeamMapper.ToRosteredPlayers(roster, rosterPositions));
    }
}
