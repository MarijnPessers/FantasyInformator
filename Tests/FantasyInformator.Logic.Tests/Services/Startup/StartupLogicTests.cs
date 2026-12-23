using FantasyInformator.Database.Services;
using FantasyInformator.Logic.Services.Startup;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Services.Startup;

/// <summary>
/// Tests <see cref="StartupLogic"/>.
/// </summary>
[TestClass]
public sealed class StartupLogicTests(TestContext testContext)
{
    private IDatabaseWakeUpService _databaseWakeUpService = null!;
    private IUnsavedLimitedCallDataChecker _unsavedLimitedCallDataChecker = null!;
    private StartupLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in wake-up service and a stand-in check for unsaved data.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWakeUpService = Substitute.For<IDatabaseWakeUpService>();
        _unsavedLimitedCallDataChecker = Substitute.For<IUnsavedLimitedCallDataChecker>();
        _logic = new StartupLogic(_databaseWakeUpService, _unsavedLimitedCallDataChecker);
    }

    /// <summary>
    /// Checks that the logic returns what the wake-up service returns.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task StartUpAsync_ShouldReturnWhatTheServiceReturns_WhenCalled(bool isAwake)
    {
        _ = _databaseWakeUpService.WakeUpAsync(testContext.CancellationToken).Returns(isAwake);

        var result = await _logic.StartUpAsync(testContext.CancellationToken);

        Assert.AreEqual(isAwake, result);
    }

    /// <summary>
    /// Checks that the logic checks for unsaved data when the database answers.
    /// </summary>
    [TestMethod]
    public async Task StartUpAsync_ShouldCheckForUnsavedData_WhenTheDatabaseAnswers()
    {
        _ = _databaseWakeUpService.WakeUpAsync(testContext.CancellationToken).Returns(true);

        _ = await _logic.StartUpAsync(testContext.CancellationToken);

        await _unsavedLimitedCallDataChecker.Received(1)
            .RegisterLimitedCallsWithUnsavedDataAsync(testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the logic doesn't check for unsaved data when the database doesn't answer.
    /// </summary>
    [TestMethod]
    public async Task StartUpAsync_ShouldNotCheckForUnsavedData_WhenTheDatabaseDoesNotAnswer()
    {
        _ = _databaseWakeUpService.WakeUpAsync(testContext.CancellationToken).Returns(false);

        _ = await _logic.StartUpAsync(testContext.CancellationToken);

        await _unsavedLimitedCallDataChecker.DidNotReceive()
            .RegisterLimitedCallsWithUnsavedDataAsync(Arg.Any<CancellationToken>());
    }
}
