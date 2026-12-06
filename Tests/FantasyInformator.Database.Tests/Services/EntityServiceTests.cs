using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="EntityService{TModel}"/> through <see cref="PlayerService"/>, with a stand-in read service.
/// </summary>
[TestClass]
public sealed class EntityServiceTests(TestContext testContext)
{
    private IDatabaseReadService _databaseReadService = null!;
    private PlayerService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in read service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _service = new PlayerService(_databaseReadService);
    }

    /// <summary>
    /// Checks that the service returns the models the read service gives.
    /// </summary>
    [TestMethod]
    public async Task GetAll_ShouldReturnTheModelsOfTheReadService_WhenCalledAsync()
    {
        var players = new List<Player> { new() { ExternalId = "TestExternalId", Name = "TestPlayer" } };
        _ = _databaseReadService.GetAll<Player>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<Player>>(players));

        var result = await _service.GetAll(testContext.CancellationToken);

        Assert.AreSame(players, result);
    }
}
