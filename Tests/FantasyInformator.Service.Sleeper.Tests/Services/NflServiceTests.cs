using System.Globalization;
using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the NFL service.
/// </summary>
[TestClass]
public sealed class NflServiceTests(TestContext testContext)
{
    private const int Year = 2025;
    private const string StatePath = "state/nfl";
    private const string UnreadableAnswer = "TestUnreadableAnswer";

    private SleeperModels.State _state = null!;
    private SleeperApiStandIn _sleeperApi = null!;
    private NflService _service = null!;

    /// <summary>
    /// Makes a state, the stand-in for the web API and the service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _state = new Fixture()
            .Build<SleeperModels.State>()
            .With(state => state.Season, Year.ToString(CultureInfo.InvariantCulture))
            .Create();
        _sleeperApi = new SleeperApiStandIn();
        _service = new NflService(_sleeperApi.HttpClientFactory, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Disposes the stand-in for the web API.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _sleeperApi.Dispose();

    /// <summary>
    /// Checks that the season has the year and week of the state.
    /// </summary>
    [TestMethod]
    public async Task GetStateAsync_ShouldReturnSeason_WhenAnswerHoldsState()
    {
        _sleeperApi.SetAnswer(StatePath, _state);

        var result = await _service.GetStateAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        var season = Assert.ContainsSingle(result.Data);
        Assert.AreEqual(Year, season.Year);
        Assert.AreEqual(_state.Week, season.CurrentWeek);
    }

    /// <summary>
    /// Checks that the season is also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetStateAsync_ShouldReturnSeason_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(StatePath, _state);

        var result = await ((INflService)_service).GetStateAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetStateAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(StatePath, UnreadableAnswer);

        var result = await _service.GetStateAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }
}
