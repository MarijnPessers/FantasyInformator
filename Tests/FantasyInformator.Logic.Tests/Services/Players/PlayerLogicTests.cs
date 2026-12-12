using AutoFixture;
using FantasyInformator.Domain.Players;
using FantasyInformator.Logic.Services.Players;
using NSubstitute;
using IDatabasePlayerService = FantasyInformator.Database.Services.Players.IPlayerService;
using ISleeperPlayerService = FantasyInformator.Service.Sleeper.Services.IPlayerService;

namespace FantasyInformator.Logic.Tests.Services.Players;

/// <summary>
/// Tests <see cref="PlayerLogic"/>.
/// </summary>
[TestClass]
public sealed class PlayerLogicTests(TestContext testContext)
{
    private const int PlayerCount = 3;

    private IReadOnlyList<Player> _players = null!;
    private DateTime _timestamp;
    private ISleeperPlayerService _sleeperPlayerService = null!;
    private IDatabasePlayerService _databasePlayerService = null!;
    private PlayerLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in Sleeper player service, a stand-in Database player service, three players and a
    /// timestamp.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _players =
        [
            .. fixture.CreateMany<string>(PlayerCount).Select(externalId => new Player { ExternalId = externalId }),
        ];
        _timestamp = fixture.Create<DateTime>();
        _sleeperPlayerService = Substitute.For<ISleeperPlayerService>();
        _databasePlayerService = Substitute.For<IDatabasePlayerService>();
        _logic = new PlayerLogic(_sleeperPlayerService, _databasePlayerService);
    }

    /// <summary>
    /// Checks that the logic returns false when the Sleeper player service returns null.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldReturnFalse_WhenSleeperReturnsNull()
    {
        SetSleeperToReturnNull();

        var result = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that the logic saves nothing when the Sleeper player service returns null.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldNotSave_WhenSleeperReturnsNull()
    {
        SetSleeperToReturnNull();

        _ = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        _ = await _databasePlayerService.DidNotReceive().SaveAllAsync(
            Arg.Any<IReadOnlyList<Player>>(),
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the logic saves the players and the timestamp that the Sleeper player service returns.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldSavePlayersWithTimestamp_WhenSleeperReturnsPlayers()
    {
        SetSleeperToReturnPlayers();

        _ = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        _ = await _databasePlayerService.Received(1).SaveAllAsync(
            _players,
            _timestamp,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the logic returns what the save of the Database player service returns.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task ImportAllPlayersAsync_ShouldReturnSaveResult_WhenSleeperReturnsPlayers(bool saveResult)
    {
        SetSleeperToReturnPlayers();
        _ = _databasePlayerService.SaveAllAsync(_players, _timestamp, testContext.CancellationToken)
            .Returns(saveResult);

        var result = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        Assert.AreEqual(saveResult, result);
    }

    /// <summary>
    /// Lets the Sleeper player service return null.
    /// </summary>
    private void SetSleeperToReturnNull() =>
        _ = _sleeperPlayerService.GetPlayersAsync(testContext.CancellationToken)
            .Returns(((IReadOnlyList<Player> Players, DateTime Timestamp)?)null);

    /// <summary>
    /// Lets the Sleeper player service return the players and the timestamp.
    /// </summary>
    private void SetSleeperToReturnPlayers() =>
        _ = _sleeperPlayerService.GetPlayersAsync(testContext.CancellationToken)
            .Returns(((IReadOnlyList<Player> Players, DateTime Timestamp)?)(_players, _timestamp));
}
