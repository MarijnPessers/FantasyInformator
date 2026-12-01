using FantasyInformator.Database.Services;
using FantasyInformator.Logic.Services.Databases;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Services.Databases;

/// <summary>
/// Tests <see cref="DatabaseWakeUpLogic"/>.
/// </summary>
[TestClass]
public sealed class DatabaseWakeUpLogicTests(TestContext testContext)
{
    private IDatabaseWakeUpService _databaseWakeUpService = null!;
    private DatabaseWakeUpLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in wake-up service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWakeUpService = Substitute.For<IDatabaseWakeUpService>();
        _logic = new DatabaseWakeUpLogic(_databaseWakeUpService);
    }

    /// <summary>
    /// Checks that the logic returns what the wake-up service returns.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task WakeUpAsync_ShouldReturnWhatTheServiceReturns_WhenCalled(bool isAwake)
    {
        _ = _databaseWakeUpService.WakeUpAsync(testContext.CancellationToken).Returns(isAwake);

        var result = await _logic.WakeUpAsync(testContext.CancellationToken);

        Assert.AreEqual(isAwake, result);
    }
}
