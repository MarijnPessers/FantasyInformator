using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="EntityService{TModel, TDatabaseModel}"/> through <see cref="PlayerService"/>, with stand-ins for the
/// read and write service.
/// </summary>
[TestClass]
public sealed class EntityServiceTests(TestContext testContext)
{
    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private PlayerService _service = null!;

    /// <summary>
    /// Makes the service with stand-ins for the read and write service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _service = new PlayerService(_databaseReadService, _databaseWriteService);
    }

    /// <summary>
    /// Checks that the service returns the database models the read service gives, as models.
    /// </summary>
    [TestMethod]
    public async Task GetAll_ShouldReturnTheDatabaseModelsAsModels_WhenCalledAsync()
    {
        var playerDbs = new List<PlayerDb>
        {
            new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = "TestPlayer" },
        };
        _ = _databaseReadService.GetAll<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(playerDbs));

        var result = await _service.GetAll(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(["TestPlayer"], result.Select(player => player.Name).ToList());
    }

    /// <summary>
    /// Checks that the service returns null when the read service gives null.
    /// </summary>
    [TestMethod]
    public async Task GetAll_ShouldReturnNull_WhenTheReadFails()
    {
        _ = _databaseReadService.GetAll<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(null));

        var result = await _service.GetAll(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service gives the write service each model that isn't skipped as a database model with the save
    /// action of its tracking state.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldGiveTheWriteServiceTheSaveActionOfEachState_WhenModelsHaveDifferentStates()
    {
        IReadOnlyList<(SaveAction Action, PlayerDb DatabaseModel)> changes = [];
        _ = _databaseWriteService.SaveAll(
            Arg.Do<IReadOnlyList<(SaveAction Action, PlayerDb DatabaseModel)>>(x => changes = x),
            testContext.CancellationToken);
        List<Player> players =
        [
            CreatePlayer("TestNewPlayer", TrackingState.New),
            CreatePlayer("TestPendingPlayer", TrackingState.Pending),
            CreatePlayer("TestDeletedPlayer", TrackingState.Deleted),
            CreatePlayer("TestUnchangedPlayer", TrackingState.Unchanged),
        ];

        _ = await _service.SaveAll(players, testContext.CancellationToken);

        Assert.AreSequenceEqual(
            [SaveAction.Add, SaveAction.Update, SaveAction.Delete],
            changes.Select(change => change.Action).ToList());
        Assert.AreSequenceEqual(
            ["TestNewPlayer", "TestPendingPlayer", "TestDeletedPlayer"],
            changes.Select(change => change.DatabaseModel.Name).ToList());
    }

    private static Player CreatePlayer(string name, TrackingState state) =>
        new() { Id = Guid.NewGuid(), ExternalId = $"{name}ExternalId", Name = name, State = state };
}
