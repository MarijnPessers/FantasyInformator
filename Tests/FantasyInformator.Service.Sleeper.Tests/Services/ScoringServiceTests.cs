using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the scoring service.
/// </summary>
[TestClass]
public sealed class ScoringServiceTests(TestContext testContext)
{
    private const int MatchupCount = 3;
    private const int Week = 7;
    private const string LeagueId = "TestLeagueId";
    private const string MatchupsPath = "league/TestLeagueId/matchups/7";
    private const string UnreadableAnswer = "TestUnreadableAnswer";

    private List<SleeperModels.Matchup> _matchups = null!;
    private SleeperApiStandIn _sleeperApi = null!;
    private ScoringService _service = null!;

    /// <summary>
    /// Makes three matchups, the stand-in for the web API and the service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _matchups = [.. new Fixture().CreateMany<SleeperModels.Matchup>(MatchupCount)];
        _sleeperApi = new SleeperApiStandIn();
        _service = new ScoringService(_sleeperApi.HttpClientFactory, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Disposes the stand-in for the web API.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _sleeperApi.Dispose();

    /// <summary>
    /// Checks that each player of the three matchups gets a fantasy score in one list.
    /// </summary>
    [TestMethod]
    public async Task GetMatchupsAsync_ShouldReturnFantasyScoreOfEachPlayer_WhenAnswerHoldsMatchups()
    {
        _sleeperApi.SetAnswer(MatchupsPath, _matchups);

        var result = await _service.GetMatchupsAsync(LeagueId, Week, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueId, result.LeagueInstanceExternalId);
        Assert.AreSequenceEqual(
            _matchups.SelectMany(matchup => matchup.PlayersPoints.Keys).ToList(),
            [.. result.Data.Select(fantasyScore => fantasyScore.GameAppearance!.Player!.ExternalId)]);
    }

    /// <summary>
    /// Checks that the fantasy scores are also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetMatchupsAsync_ShouldReturnFantasyScores_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(MatchupsPath, _matchups);

        var result = await ((IScoringService)_service).GetMatchupsAsync(LeagueId, Week, testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsNotEmpty(result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetMatchupsAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(MatchupsPath, UnreadableAnswer);

        var result = await _service.GetMatchupsAsync(LeagueId, Week, testContext.CancellationToken);

        Assert.IsNull(result);
    }
}
