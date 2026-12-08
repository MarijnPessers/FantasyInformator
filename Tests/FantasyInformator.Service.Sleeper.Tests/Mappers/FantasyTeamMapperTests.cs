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
    private Fixture _fixture = null!;
    private FantasyTeamMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new FantasyTeamMapper();
    }

    /// <summary>
    /// Checks that roster id 7 becomes the external id "7", and that the owner id and the team name of the league
    /// user are copied.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdOwnerAndTeamName_WhenRosterAndLeagueUserAreGiven()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.RosterId = 7;
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();

        var result = _mapper.Map((roster, leagueUser));

        Assert.AreEqual("7", result.ExternalId);
        Assert.AreEqual(roster.OwnerId, result.Owner!.ExternalId);
        Assert.AreEqual(leagueUser.Metadata.TeamName, result.Name);
    }

    /// <summary>
    /// Checks that a roster without an owner or a league user gives no owner and an empty name.
    /// </summary>
    [TestMethod]
    public void Map_ShouldLeaveOwnerNullAndNameEmpty_WhenThereIsNoOwnerAndNoLeagueUser()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.OwnerId = null;

        var result = _mapper.Map((roster, null));

        Assert.IsNull(result.Owner);
        Assert.AreEqual(string.Empty, result.Name);
    }

    /// <summary>
    /// Checks that a league user without a team name gives an empty name.
    /// </summary>
    [TestMethod]
    public void Map_ShouldLeaveNameEmpty_WhenLeagueUserHasNoTeamName()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();
        leagueUser.Metadata.TeamName = null;

        var result = _mapper.Map((roster, leagueUser));

        Assert.AreEqual(string.Empty, result.Name);
    }

    /// <summary>
    /// Checks that an empty owner id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenOwnerIdIsEmpty()
    {
        var roster = _fixture.Create<SleeperModels.Roster>();
        roster.OwnerId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((roster, null)));
    }
}
