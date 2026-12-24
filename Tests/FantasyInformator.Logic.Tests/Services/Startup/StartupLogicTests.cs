using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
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
    private ILastApiCallService _databaseLastApiCallService = null!;
    private IUnsavedLimitedCallDataChecker _unsavedLimitedCallDataChecker = null!;
    private StartupLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in for each service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWakeUpService = Substitute.For<IDatabaseWakeUpService>();
        _unsavedLimitedCallDataChecker = Substitute.For<IUnsavedLimitedCallDataChecker>();
        _databaseLastApiCallService = Substitute.For<ILastApiCallService>();
        _logic = new StartupLogic(_databaseWakeUpService, _databaseLastApiCallService, _unsavedLimitedCallDataChecker);
    }

    /// <summary>
    /// Checks that the logic returns whether the last-call times are loaded.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task LoadLastCallTimesAsync_ShouldReturnWhatTheServiceReturns_WhenCalled(bool isLoaded)
    {
        _ = _databaseLastApiCallService.LoadAllAsync(testContext.CancellationToken).Returns(isLoaded);

        var result = await _logic.LoadLastCallTimesAsync(testContext.CancellationToken);

        Assert.AreEqual(isLoaded, result);
    }

    /// <summary>
    /// Checks that the logic returns what the wake-up service returns.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task WakeUpDatabaseAsync_ShouldReturnWhatTheServiceReturns_WhenCalled(bool isAwake)
    {
        _ = _databaseWakeUpService.WakeUpAsync(testContext.CancellationToken).Returns(isAwake);

        var result = await _logic.WakeUpDatabaseAsync(testContext.CancellationToken);

        Assert.AreEqual(isAwake, result);
    }

    /// <summary>
    /// Checks that the logic checks for unsaved data.
    /// </summary>
    [TestMethod]
    public async Task CheckForUnsavedLimitedCallDataAsync_ShouldCheckForUnsavedData_WhenCalled()
    {
        await _logic.CheckForUnsavedLimitedCallDataAsync(testContext.CancellationToken);

        await _unsavedLimitedCallDataChecker.Received(1)
            .RegisterLimitedCallsWithUnsavedDataAsync(testContext.CancellationToken);
    }
}
