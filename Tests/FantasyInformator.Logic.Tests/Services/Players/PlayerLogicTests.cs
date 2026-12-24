using AutoFixture;
using FantasyInformator.Domain.Players;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.Shared.ExternalData;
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
    private const string CallerName = "TestCallerName";

    private ImportedData<Player> _importedPlayers = null!;
    private ISleeperPlayerService _sleeperPlayerService = null!;
    private IDatabasePlayerService _databasePlayerService = null!;
    private PlayerLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in Sleeper player service, a stand-in Database player service, and imported data
    /// of three players with a timestamp and a caller name.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        IReadOnlyList<Player> players =
        [
            .. fixture.CreateMany<string>(PlayerCount).Select(externalId => new Player { ExternalId = externalId }),
        ];
        _importedPlayers = new ImportedData<Player>(players, fixture.Create<DateTime>(), CallerName);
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
            Arg.Any<ImportedData<Player>>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the logic saves the imported data that the Sleeper player service returns.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldSaveImportedPlayers_WhenSleeperReturnsPlayers()
    {
        SetSleeperToReturnPlayers();

        _ = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        _ = await _databasePlayerService.Received(1).SaveAllAsync(_importedPlayers, testContext.CancellationToken);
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
        _ = _databasePlayerService.SaveAllAsync(_importedPlayers, testContext.CancellationToken)
            .Returns(saveResult);

        var result = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        Assert.AreEqual(saveResult, result);
    }

    /// <summary>
    /// Checks that the logic cleans up the limited-call data of the imported players when they are saved.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldCleanUpLimitedCallData_WhenPlayersAreSaved()
    {
        SetSleeperToReturnPlayers();
        _ = _databasePlayerService.SaveAllAsync(_importedPlayers, testContext.CancellationToken)
            .Returns(true);

        _ = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        _sleeperPlayerService.Received(1).CleanUpLimitedCallData(CallerName);
    }

    /// <summary>
    /// Checks that the logic doesn't clean up the limited-call data when the save fails.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldNotCleanUpLimitedCallData_WhenSaveFails()
    {
        SetSleeperToReturnPlayers();
        _ = _databasePlayerService.SaveAllAsync(_importedPlayers, testContext.CancellationToken)
            .Returns(false);

        _ = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        _sleeperPlayerService.DidNotReceive().CleanUpLimitedCallData(Arg.Any<string?>());
    }

    /// <summary>
    /// Checks that getting all players throws, because it isn't implemented.
    /// </summary>
    [TestMethod]
    public async Task GetAllPlayersAsync_ShouldThrow_WhenCalled() =>
        _ = await Assert.ThrowsExactlyAsync<NotImplementedException>(
            () => _logic.GetAllPlayersAsync(testContext.CancellationToken));

    /// <summary>
    /// Lets the Sleeper player service return null.
    /// </summary>
    private void SetSleeperToReturnNull() =>
        _ = _sleeperPlayerService.GetPlayersAsync(testContext.CancellationToken)
            .Returns((ImportedData<Player>?)null);

    /// <summary>
    /// Lets the Sleeper player service return the imported players.
    /// </summary>
    private void SetSleeperToReturnPlayers() =>
        _ = _sleeperPlayerService.GetPlayersAsync(testContext.CancellationToken)
            .Returns(_importedPlayers);
}
