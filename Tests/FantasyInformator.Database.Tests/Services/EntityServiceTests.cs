using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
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
        _service = new PlayerService(
            _databaseReadService,
            _databaseWriteService,
            Substitute.For<IDatabaseModelComparer>(),
            Substitute.For<ILastApiCallService>(),
            Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Checks that the service returns the database models the read service gives, as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheDatabaseModelsAsModels_WhenCalledAsync()
    {
        var playerDbs = new List<PlayerDb>
        {
            new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = "TestPlayer" },
        };
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(playerDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(["TestPlayer"], result.Select(player => player.Name).ToList());
    }

    /// <summary>
    /// Checks that the service returns null when the read service gives null.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnNull_WhenTheReadFails()
    {
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(null));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service gives the write service each model as a database model in the list of its tracking state,
    /// and leaves out the unchanged ones.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheListOfEachState_WhenModelsHaveDifferentStates()
    {
        List<Player> players =
        [
            CreatePlayer("TestNewPlayer", TrackingState.New),
            CreatePlayer("TestPendingPlayer", TrackingState.Pending),
            CreatePlayer("TestDeletedPlayer", TrackingState.Deleted),
            CreatePlayer("TestUnchangedPlayer", TrackingState.Unchanged),
        ];

        _ = await _service.SaveAllAsync(players, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == "TestNewPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate => toUpdate.Count == 1 && toUpdate[0].Name == "TestPendingPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toDelete => toDelete.Count == 1 && toDelete[0].Name == "TestDeletedPlayer"),
            testContext.CancellationToken);
    }

    private static Player CreatePlayer(string name, TrackingState state) =>
        new() { Id = Guid.NewGuid(), ExternalId = $"{name}ExternalId", Name = name, State = state };
}
