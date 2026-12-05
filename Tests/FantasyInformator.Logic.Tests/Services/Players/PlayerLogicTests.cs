using FantasyInformator.Domain.Players;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.Service.Sleeper.Services.Interfaces;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Services.Players;

/// <summary>
/// Tests <see cref="PlayerLogic"/>.
/// </summary>
[TestClass]
public sealed class PlayerLogicTests(TestContext testContext)
{
    private IPlayerService _sleeperPlayerService = null!;
    private PlayerLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in Sleeper player service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sleeperPlayerService = Substitute.For<IPlayerService>();
        _logic = new PlayerLogic(_sleeperPlayerService);
    }

    /// <summary>
    /// Checks that the logic returns false when the Sleeper player service returns null.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAsync_ShouldReturnFalse_WhenSleeperReturnsNull()
    {
        _ = _sleeperPlayerService.GetPlayersAsync(testContext.CancellationToken)
            .Returns(((IReadOnlyList<Player> Players, DateTime Timestamp)?)null);

        var result = await _logic.ImportAllPlayersAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
    }
}
