using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.FantasyTeams;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services.FantasyTeams;

/// <summary>
/// Tests the database service for owners, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class OwnerServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string OwnerName = "TestOwner";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private OwnerService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _service = new OwnerService(_databaseReadService, _databaseWriteService, _importedDataService);
    }

    /// <summary>
    /// Checks that the owners in the database are returned as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheOwnersAsModels_WhenTheDatabaseHasOwners()
    {
        List<OwnerDb> ownerDbs =
        [
            new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = OwnerName },
        ];
        _ = _databaseReadService.GetAllAsync<OwnerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<OwnerDb>?>(ownerDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([OwnerName], result.Select(owner => owner.Name).ToList());
    }

    /// <summary>
    /// Checks that a new owner is given to the write service as a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheDatabaseModel_WhenTheOwnerIsNew()
    {
        List<Owner> owners = [CreateOwner()];

        _ = await _service.SaveAllAsync(owners, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<OwnerDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == OwnerName),
            Arg.Is<IReadOnlyList<OwnerDb>>(toUpdate => toUpdate.Count == 0),
            Arg.Is<IReadOnlyList<OwnerDb>>(toDelete => toDelete.Count == 0),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an imported owner is mapped to a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldMapTheImportedOwner_WhenThereIsACallerName()
    {
        var importedData = new ImportedData<Owner>([CreateOwner()], CalledAtUtc, CallerName);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Is<Func<EntityMapContext, IEnumerable<OwnerDb>>>(mapImportedModels =>
                mapImportedModels(new EntityMapContext()).Single().Name == OwnerName),
            CallerName,
            string.Empty,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Returns a new owner.
    /// </summary>
    private static Owner CreateOwner() =>
        new()
        {
            Id = Guid.NewGuid(),
            ExternalId = "TestExternalId",
            Name = OwnerName,
            State = TrackingState.New,
        };
}
