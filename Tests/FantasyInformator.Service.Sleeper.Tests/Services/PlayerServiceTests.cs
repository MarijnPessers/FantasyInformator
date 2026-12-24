using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the player service.
/// </summary>
[TestClass]
public sealed class PlayerServiceTests(TestContext testContext)
{
    private const string PlayersPath = "players/nfl";
    private const string UnreadableAnswer = "TestUnreadableAnswer";

    private Dictionary<string, SleeperModels.Player> _playerByPlayerId = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private SleeperApiStandIn _sleeperApi = null!;
    private PlayerService _service = null!;

    /// <summary>
    /// Makes three players, the stand-ins and the service, with a last call of 25 hours ago.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _playerByPlayerId = new Fixture().Create<Dictionary<string, SleeperModels.Player>>();
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _sleeperApi = new SleeperApiStandIn();
        _service = new PlayerService(
            _sleeperApi.HttpClientFactory,
            _limitedCallRegister,
            Substitute.For<ILimitedCallDataFile>(),
            Substitute.For<INoticeBoard>());
        SetLastCall(TimeSpan.FromHours(25));
    }

    /// <summary>
    /// Disposes the stand-in for the web API.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _sleeperApi.Dispose();

    /// <summary>
    /// Checks that each of the three players is returned with their player id.
    /// </summary>
    [TestMethod]
    public async Task GetPlayersAsync_ShouldReturnPlayers_WhenAnswerHoldsPlayers()
    {
        _sleeperApi.SetAnswer(PlayersPath, _playerByPlayerId);

        var result = await _service.GetPlayersAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(
            _playerByPlayerId.Keys.ToList(),
            [.. result.Data.Select(player => player.ExternalId)]);
    }

    /// <summary>
    /// Checks that no players are returned when the answer holds null.
    /// </summary>
    [TestMethod]
    public async Task GetPlayersAsync_ShouldReturnNoPlayers_WhenAnswerHoldsNull()
    {
        _sleeperApi.SetAnswer(PlayersPath, answer: null);

        var result = await _service.GetPlayersAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsEmpty(result.Data);
    }

    /// <summary>
    /// Checks that the players are also returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetPlayersAsync_ShouldReturnPlayers_WhenNoCancellationTokenIsGiven()
    {
        _sleeperApi.SetAnswer(PlayersPath, _playerByPlayerId);

        var result = await ((IPlayerService)_service).GetPlayersAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.HasCount(_playerByPlayerId.Count, result.Data);
    }

    /// <summary>
    /// Checks that null is returned when the answer is no JSON.
    /// </summary>
    [TestMethod]
    public async Task GetPlayersAsync_ShouldReturnNull_WhenAnswerIsUnreadable()
    {
        _sleeperApi.SetAnswerText(PlayersPath, UnreadableAnswer);

        var result = await _service.GetPlayersAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned when the last call was 23 hours ago.
    /// </summary>
    [TestMethod]
    public async Task GetPlayersAsync_ShouldReturnNull_WhenLastCallWasLessThanOneDayAgo()
    {
        _sleeperApi.SetAnswer(PlayersPath, _playerByPlayerId);
        SetLastCall(TimeSpan.FromHours(23));

        var result = await _service.GetPlayersAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Lets the register give a last call of the given time ago.
    /// </summary>
    private void SetLastCall(TimeSpan timeSinceLastCall)
    {
        var lastCallUtc = DateTime.UtcNow - timeSinceLastCall;
        _ = _limitedCallRegister.TryGetLastCallTime(Arg.Any<string>(), out Arg.Any<DateTime>()).Returns(callInfo =>
        {
            callInfo[1] = lastCallUtc;
            return true;
        });
    }
}
