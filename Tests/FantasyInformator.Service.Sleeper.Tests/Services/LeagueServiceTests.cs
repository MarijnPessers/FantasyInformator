using System.Globalization;
using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the league service.
/// </summary>
[TestClass]
public sealed class LeagueServiceTests(TestContext testContext)
{
    private const int Year = 2025;
    private const string UserId = "TestUserId";
    private const string LeaguesOfUserPath = "user/TestUserId/leagues/nfl/2025";
    private const string LeagueId = "TestLeagueId";
    private const string LeaguePath = "league/TestLeagueId";
    private const string UnreadableAnswer = "TestUnreadableAnswer";

    private Fixture _fixture = null!;
    private SleeperApiStandIn _sleeperApi = null!;
    private LeagueService _service = null!;

    /// <summary>
    /// Makes the Fixture, the stand-in for the web API and the service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _sleeperApi = new SleeperApiStandIn();
        _service = new LeagueService(_sleeperApi.HttpClientFactory, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Disposes the stand-in for the web API.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _sleeperApi.Dispose();

    /// <summary>
    /// Checks that each of the three leagues gives a league instance, in the same order.
    /// </summary>
    [TestMethod]
    public async Task GetLeaguesOfUserAsync_ShouldReturnLeagueInstances_WhenAnswerHoldsLeagues()
    {
        List<SleeperModels.League> leagues = [CreateLeague(), CreateLeague(), CreateLeague()];
        _sleeperApi.SetAnswer(LeaguesOfUserPath, leagues);

        var result = await _service.GetLeaguesOfUserAsync(UserId, Year, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(string.Empty, result.LeagueInstanceExternalId);
        Assert.AreSequenceEqual(
            leagues.Select(league => league.LeagueId).ToList(),
            [.. result.Data.Select(leagueInstance => leagueInstance.ExternalId)]);
    }

    /// <summary>
    /// Checks that the league instances are also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetLeaguesOfUserAsync_ShouldReturnLeagueInstances_WhenNoCancellationTokenIsGiven()
    {
        List<SleeperModels.League> leagues = [CreateLeague(), CreateLeague(), CreateLeague()];
        _sleeperApi.SetAnswer(LeaguesOfUserPath, leagues);

        var result = await ((ILeagueService)_service).GetLeaguesOfUserAsync(UserId, Year, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(leagues.Count, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetLeaguesOfUserAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(LeaguesOfUserPath, UnreadableAnswer);

        var result = await _service.GetLeaguesOfUserAsync(UserId, Year, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the league instance has the league id, previous league id, name and year of the league.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueAsync_ShouldReturnLeagueInstance_WhenAnswerHoldsLeague()
    {
        var league = CreateLeague();
        _sleeperApi.SetAnswer(LeaguePath, league);

        var result = await _service.GetLeagueAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        var leagueInstance = Assert.ContainsSingle(result.Data);
        Assert.AreEqual(league.LeagueId, leagueInstance.ExternalId);
        Assert.AreEqual(league.PreviousLeagueId, leagueInstance.PreviousExternalId);
        Assert.AreEqual(league.LeagueId, leagueInstance.League!.ExternalId);
        Assert.AreEqual(league.Name, leagueInstance.League.Name);
        Assert.AreEqual(Year, leagueInstance.Season!.Year);
    }

    /// <summary>
    /// Checks that the league instance has a league slot for each roster position, for IR and for taxi.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueAsync_ShouldReturnLeagueSlots_WhenAnswerHoldsLeague()
    {
        var league = CreateLeague();
        _sleeperApi.SetAnswer(LeaguePath, league);

        var result = await _service.GetLeagueAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        var leagueInstance = Assert.ContainsSingle(result.Data);
        Assert.AreSequenceEqual(
            [.. league.RosterPositions, "IR", "TAX"],
            leagueInstance.LeagueSlots!.Select(leagueSlot => leagueSlot.Slot!.ExternalId).ToList());
    }

    /// <summary>
    /// Checks that the league instance is also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueAsync_ShouldReturnLeagueInstance_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(LeaguePath, CreateLeague());

        var result = await ((ILeagueService)_service).GetLeagueAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetLeagueAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(LeaguePath, UnreadableAnswer);

        var result = await _service.GetLeagueAsync(LeagueId, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Makes a league with a season that is a year, three roster positions, IR slots and taxi slots.
    /// </summary>
    private SleeperModels.League CreateLeague() =>
        _fixture
            .Build<SleeperModels.League>()
            .With(league => league.Season, Year.ToString(CultureInfo.InvariantCulture))
            .Create();
}
