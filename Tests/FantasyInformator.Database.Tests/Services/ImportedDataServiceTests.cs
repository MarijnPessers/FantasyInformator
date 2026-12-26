using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Shared.Database;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="ImportedDataService"/> with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class ImportedDataServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string LeagueInstanceExternalId = "TestLeagueInstanceExternalId";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private static readonly Guid ExistingPlayerId = Guid.NewGuid();

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseModelComparer _databaseModelComparer = null!;
    private IImportedDataWriteService _importedDataWriteService = null!;
    private ImportedDataService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses, and an empty database.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>([]));
        _ = _databaseReadService.GetKeyMappingsAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>?>(
                new Dictionary<Type, IReadOnlyDictionary<string, Guid>>()));
        _databaseModelComparer = Substitute.For<IDatabaseModelComparer>();
        _importedDataWriteService = Substitute.For<IImportedDataWriteService>();
        _ = _importedDataWriteService.SaveAllAsync<PlayerDb>(default!, default!, default!, default!, default, default)
            .ReturnsForAnyArgs(true);
        _service = new ImportedDataService(_databaseReadService, _databaseModelComparer, _importedDataWriteService);
    }

    /// <summary>
    /// Checks that an imported database model that isn't in the database is given to the write service to add.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldAddTheImportedDatabaseModel_WhenItIsNotInTheDatabase()
    {
        SetForeignKeysValid(areForeignKeysValid: true);

        var result = await SaveAllAsync();

        Assert.IsTrue(result);
        _ = await _importedDataWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == "TestPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate => toUpdate.Count == 0),
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that nothing is saved when a referenced unique key is missing from the database.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalseAndSaveNothing_WhenAForeignKeyIsMissing()
    {
        SetForeignKeysValid(areForeignKeysValid: false);

        var result = await SaveAllAsync();

        Assert.IsFalse(result);
        _ = await _importedDataWriteService.DidNotReceiveWithAnyArgs()
            .SaveAllAsync<PlayerDb>(default!, default!, default!, default!, default, default);
    }

    /// <summary>
    /// Checks that a changed player is updated under the Id of the existing player.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldUpdateUnderTheExistingId_WhenTheImportedPlayerIsChanged()
    {
        SetForeignKeysValid(areForeignKeysValid: true);
        SetExistingPlayer(hasSameValues: false);

        var result = await SaveAllAsync();

        Assert.IsTrue(result);
        _ = await _importedDataWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 0),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate =>
                toUpdate.Count == 1 && toUpdate[0].Id == ExistingPlayerId && toUpdate[0].Name == "TestPlayer"),
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an unchanged player is neither added nor updated.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldLeaveOutThePlayer_WhenTheImportedPlayerIsUnchanged()
    {
        SetForeignKeysValid(areForeignKeysValid: true);
        SetExistingPlayer(hasSameValues: true);

        var result = await SaveAllAsync();

        Assert.IsTrue(result);
        _ = await _importedDataWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 0),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate => toUpdate.Count == 0),
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that nothing is saved when the key mappings can't be read.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalseAndSaveNothing_WhenTheKeyMappingsAreNotRead()
    {
        SetForeignKeysValid(areForeignKeysValid: true);
        _ = _databaseReadService.GetKeyMappingsAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>?>(null));

        var result = await SaveAllAsync();

        Assert.IsFalse(result);
        _ = await _importedDataWriteService.DidNotReceiveWithAnyArgs()
            .SaveAllAsync<PlayerDb>(default!, default!, default!, default!, default, default);
    }

    /// <summary>
    /// Sets what the stand-in returns for the check of the foreign keys.
    /// </summary>
    private void SetForeignKeysValid(bool areForeignKeysValid) =>
        _ = _databaseModelComparer.ValidateForeignKeys(
                Arg.Any<IEnumerable<PlayerDb>>(),
                Arg.Any<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>>())
            .Returns(areForeignKeysValid);

    /// <summary>
    /// Saves one imported player with the caller name, league instance and last-call time.
    /// </summary>
    private Task<bool> SaveAllAsync() =>
        _service.SaveAllAsync<PlayerDb>(
            _ => [new PlayerDb { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = "TestPlayer" }],
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);

    /// <summary>
    /// Puts one player with the same unique key as the imported player in the database, and sets whether both have the
    /// same values.
    /// </summary>
    private void SetExistingPlayer(bool hasSameValues)
    {
        var existingPlayer = new PlayerDb
        {
            Id = ExistingPlayerId,
            ExternalId = "TestExternalId",
            Name = "TestExistingPlayer",
        };
        List<PlayerDb> existingPlayers = [existingPlayer];
        var existingPlayersByUniqueKey = new Dictionary<string, PlayerDb> { ["TestExternalId"] = existingPlayer };

        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(existingPlayers));
        _ = _databaseModelComparer.CreateExistingDatabaseModelLookup(existingPlayers)
            .Returns(existingPlayersByUniqueKey);
        _ = _databaseModelComparer.FindMatchingDatabaseModel(Arg.Any<PlayerDb>(), existingPlayersByUniqueKey)
            .Returns(existingPlayer);
        _ = _databaseModelComparer.HasSameValues(Arg.Any<PlayerDb>(), existingPlayer)
            .Returns(hasSameValues);
    }
}
