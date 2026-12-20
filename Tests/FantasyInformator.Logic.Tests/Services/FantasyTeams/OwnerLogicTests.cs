using AutoFixture;
using FantasyInformator.Database.Services.FantasyTeams;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Logic.Services.FantasyTeams;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Services.FantasyTeams;

/// <summary>
/// Tests <see cref="OwnerLogic"/>.
/// </summary>
[TestClass]
public sealed class OwnerLogicTests(TestContext testContext)
{
    private const int OwnerCount = 3;

    private Fixture _fixture = null!;
    private IOwnerService _ownerService = null!;
    private OwnerLogic _logic = null!;

    /// <summary>
    /// Makes the Fixture and the logic with a stand-in owner service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _ownerService = Substitute.For<IOwnerService>();
        _logic = new OwnerLogic(_ownerService);
    }

    /// <summary>
    /// Checks that the logic returns the owners the owner service gives, in the same order.
    /// </summary>
    [TestMethod]
    public async Task GetAllOwnersAsync_ShouldReturnAllOwners_WhenDatabaseHasOwners()
    {
        var owners = _fixture.Build<Owner>().Without(x => x.FantasyTeams).CreateMany(OwnerCount).ToList();
        _ = _ownerService.GetAllAsync(testContext.CancellationToken).Returns(owners);

        var result = await _logic.GetAllOwnersAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(owners, result);
    }

    /// <summary>
    /// Checks that the logic returns null when the owner service gives null.
    /// </summary>
    [TestMethod]
    public async Task GetAllOwnersAsync_ShouldReturnNull_WhenTheReadFails()
    {
        _ = _ownerService.GetAllAsync(testContext.CancellationToken).Returns((IEnumerable<Owner>?)null);

        var result = await _logic.GetAllOwnersAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }
}
