using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="EntityService{TModel, TDatabaseModel}"/> through <see cref="PlayerService"/>, with a stand-in for
/// each service it uses.
/// </summary>
[TestClass]
public sealed class EntityServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string LeagueInstanceExternalId = "TestLeagueInstanceExternalId";

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private PlayerService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _service = new PlayerService(_databaseReadService, _databaseWriteService, _importedDataService);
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

    /// <summary>
    /// Checks that imported data with a caller name is saved by the imported data service, and returns its answer.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task SaveAllAsync_ShouldReturnTheAnswerOfTheImportedDataService_WhenThereIsACallerName(bool isSaved)
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        _ = _importedDataService.SaveAllAsync(
                Arg.Any<Func<EntityMapContext, IEnumerable<PlayerDb>>>(),
                CallerName,
                LeagueInstanceExternalId,
                timestamp,
                testContext.CancellationToken)
            .Returns(isSaved);

        var result = await _service.SaveAllAsync(
            new ImportedData<Player>([], timestamp, CallerName) { LeagueInstanceExternalId = LeagueInstanceExternalId },
            testContext.CancellationToken);

        Assert.AreEqual(isSaved, result);
        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Any<Func<EntityMapContext, IEnumerable<PlayerDb>>>(),
            CallerName,
            LeagueInstanceExternalId,
            timestamp,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an imported player is mapped to a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldMapTheImportedPlayer_WhenThereIsACallerName()
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var importedData = new ImportedData<Player>(
            [CreatePlayer("TestImportedPlayer", TrackingState.New)],
            timestamp,
            CallerName);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Is<Func<EntityMapContext, IEnumerable<PlayerDb>>>(mapImportedModels =>
                mapImportedModels(new EntityMapContext()).Single().Name == "TestImportedPlayer"),
            CallerName,
            string.Empty,
            timestamp,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that imported data without a caller name is saved by the write service.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldUseTheWriteService_WhenThereIsNoCallerName()
    {
        var importedData = new ImportedData<Player>(
            [CreatePlayer("TestImportedPlayer", TrackingState.New)],
            new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            CallerName: null);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == "TestImportedPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate => toUpdate.Count == 0),
            Arg.Is<IReadOnlyList<PlayerDb>>(toDelete => toDelete.Count == 0),
            testContext.CancellationToken);
        _ = await _importedDataService.DidNotReceiveWithAnyArgs()
            .SaveAllAsync<PlayerDb>(default!, default!, default!, default, default);
    }

    private static Player CreatePlayer(string name, TrackingState state) =>
        new() { Id = Guid.NewGuid(), ExternalId = $"{name}ExternalId", Name = name, State = state };
}
