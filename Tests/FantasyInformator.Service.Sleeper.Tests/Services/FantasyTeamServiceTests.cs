using System.Globalization;
using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the fantasy team service.
/// </summary>
[TestClass]
public sealed class FantasyTeamServiceTests(TestContext testContext)
{
    private const int ListLength = 3;
    private const string Username = "Test/User";
    private const string UserPath = "user/Test%2FUser";
    private const string LeagueId = "TestLeagueId";
    private const string LeaguePath = "league/TestLeagueId";
    private const string LeagueUsersPath = "league/TestLeagueId/users";
    private const string RostersPath = "league/TestLeagueId/rosters";
    private const string UnreadableAnswer = "TestUnreadableAnswer";

    private Fixture _fixture = null!;
    private List<SleeperModels.LeagueUser> _leagueUsers = null!;
    private SleeperModels.League _league = null!;
    private SleeperApiStandIn _sleeperApi = null!;
    private FantasyTeamService _service = null!;

    /// <summary>
    /// Makes the Fixture, three league users, a league, the stand-in for the web API and the service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _leagueUsers = [.. _fixture.CreateMany<SleeperModels.LeagueUser>(ListLength)];
        _league = _fixture.Create<SleeperModels.League>();
        _sleeperApi = new SleeperApiStandIn();
        _service = new FantasyTeamService(_sleeperApi.HttpClientFactory, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Disposes the stand-in for the web API.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _sleeperApi.Dispose();

    /// <summary>
    /// Checks that the user becomes an owner, also when the username holds a slash.
    /// </summary>
    [TestMethod]
    public async Task GetUserAsync_ShouldReturnOwner_WhenAnswerHoldsUser()
    {
        var user = _fixture.Create<SleeperModels.User>();
        _sleeperApi.SetAnswer(UserPath, user);

        var result = await _service.GetUserAsync(Username, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(string.Empty, result.LeagueInstanceExternalId);
        var owner = Assert.ContainsSingle(result.Data);
        Assert.AreEqual(user.UserId, owner.ExternalId);
        Assert.AreEqual(user.DisplayName, owner.Name);
    }

    /// <summary>
    /// Checks that no owner is returned when nobody has the username.
    /// </summary>
    [TestMethod]
    public async Task GetUserAsync_ShouldReturnNoOwner_WhenAnswerHoldsNull()
    {
        _sleeperApi.SetAnswer(UserPath, answer: null);

        var result = await _service.GetUserAsync(Username, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsEmpty(result.Data);
    }

    /// <summary>
    /// Checks that the owner is also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetUserAsync_ShouldReturnOwner_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(UserPath, _fixture.Create<SleeperModels.User>());

        var result = await ((IFantasyTeamService)_service).GetUserAsync(Username, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetUserAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(UserPath, UnreadableAnswer);

        var result = await _service.GetUserAsync(Username, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that each of the three league users becomes an owner, in the same order.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueUsersAsync_ShouldReturnOwners_WhenAnswerHoldsLeagueUsers()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);

        var result = await _service.GetLeagueUsersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        Assert.AreSequenceEqual(
            _leagueUsers.Select(leagueUser => leagueUser.UserId).ToList(),
            [.. result.Data.Select(owner => owner.ExternalId)]);
    }

    /// <summary>
    /// Checks that the owners are also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueUsersAsync_ShouldReturnOwners_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);

        var result = await ((IFantasyTeamService)_service).GetLeagueUsersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(ListLength, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueUsersAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(LeagueUsersPath, UnreadableAnswer);

        var result = await _service.GetLeagueUsersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that each fantasy team has the roster id of its roster, and the user id and team name of its league user.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnFantasyTeams_WhenLeagueHasRosters()
    {
        List<SleeperModels.Roster> rosters = [.. _leagueUsers.Select(leagueUser => CreateRoster(leagueUser.UserId))];
        SetLeagueAnswers(rosters);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        Assert.AreSequenceEqual(
            rosters.Select(roster => roster.RosterId.ToString(CultureInfo.InvariantCulture)).ToList(),
            [.. result.Data.Select(fantasyTeam => fantasyTeam.ExternalId)]);
        Assert.AreSequenceEqual(
            _leagueUsers.Select(leagueUser => leagueUser.UserId).ToList(),
            [.. result.Data.Select(fantasyTeam => fantasyTeam.Owner!.ExternalId)]);
        Assert.AreSequenceEqual(
            _leagueUsers.Select(leagueUser => leagueUser.Metadata.TeamName!).ToList(),
            [.. result.Data.Select(fantasyTeam => fantasyTeam.Name)]);
    }

    /// <summary>
    /// Checks that each starter is a rostered player in the slot at the same place in the roster positions of the
    /// league.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnRosteredPlayersWithSlots_WhenRosterHasStarters()
    {
        var roster = CreateRoster(_leagueUsers[0].UserId);
        SetLeagueAnswers([roster]);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        var rosteredPlayers = Assert.ContainsSingle(result.Data).RosteredPlayers!;
        Assert.AreSequenceEqual(
            roster.Starters,
            [.. rosteredPlayers.Select(rosteredPlayer => rosteredPlayer.Player!.ExternalId)]);
        Assert.AreSequenceEqual(
            _league.RosterPositions,
            [.. rosteredPlayers.Select(rosteredPlayer => rosteredPlayer.Slot!.ExternalId)]);
    }

    /// <summary>
    /// Checks that a roster without an owner gives a fantasy team without an owner and with an empty name.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnFantasyTeamWithoutOwner_WhenRosterHasNoOwner()
    {
        SetLeagueAnswers([CreateRoster(ownerId: null)]);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        var fantasyTeam = Assert.ContainsSingle(result.Data);
        Assert.IsNull(fantasyTeam.Owner);
        Assert.AreEqual(string.Empty, fantasyTeam.Name);
    }

    /// <summary>
    /// Checks that the fantasy teams are also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnFantasyTeams_WhenNoCancellationTokenIsGiven()
    {
        SetLeagueAnswers([CreateRoster(_leagueUsers[0].UserId)]);

        var result = await ((IFantasyTeamService)_service).GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.Data);
    }

    /// <summary>
    /// Checks that no fantasy teams are returned when the league has no league users.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnNoFantasyTeams_WhenLeagueHasNoLeagueUsers()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, Array.Empty<SleeperModels.LeagueUser>());
        _sleeperApi.SetAnswer(LeaguePath, _league);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        Assert.IsEmpty(result.Data);
    }

    /// <summary>
    /// Checks that no fantasy teams are returned when there is no league with the league id.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnNoFantasyTeams_WhenLeagueIsUnknown()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);
        _sleeperApi.SetAnswer(LeaguePath, answer: null);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        Assert.IsEmpty(result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer with the league users is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnNull_WhenLeagueUsersAreUnreadable()
    {
        _sleeperApi.SetAnswerText(LeagueUsersPath, UnreadableAnswer);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned when the answer with the league is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnNull_WhenLeagueIsUnreadable()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);
        _sleeperApi.SetAnswerText(LeaguePath, UnreadableAnswer);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned when the answer with the rosters is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetRostersAsync_ShouldReturnNull_WhenRostersAreUnreadable()
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);
        _sleeperApi.SetAnswer(LeaguePath, _league);
        _sleeperApi.SetAnswerText(RostersPath, UnreadableAnswer);

        var result = await _service.GetRostersAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Makes a roster with an owner id and three players who are all starters.
    /// </summary>
    private SleeperModels.Roster CreateRoster(string? ownerId)
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(ListLength)];

        return new()
        {
            RosterId = _fixture.Create<int>(),
            OwnerId = ownerId,
            Players = playerIds,
            Starters = playerIds,
        };
    }

    /// <summary>
    /// Sets the answers with the league users, the league and the rosters.
    /// </summary>
    private void SetLeagueAnswers(IReadOnlyList<SleeperModels.Roster> rosters)
    {
        _sleeperApi.SetAnswer(LeagueUsersPath, _leagueUsers);
        _sleeperApi.SetAnswer(LeaguePath, _league);
        _sleeperApi.SetAnswer(RostersPath, rosters);
    }
}
