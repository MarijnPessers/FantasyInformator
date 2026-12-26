using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Leagues;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services.Leagues;

/// <summary>
/// Tests the database service for leagues, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class LeagueServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string LeagueName = "TestLeague";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private LeagueService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _service = new LeagueService(_databaseReadService, _databaseWriteService, _importedDataService);
    }

    /// <summary>
    /// Checks that the leagues in the database are returned as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheLeaguesAsModels_WhenTheDatabaseHasLeagues()
    {
        List<LeagueDb> leagueDbs = [new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = LeagueName }];
        _ = _databaseReadService.GetAllAsync<LeagueDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<LeagueDb>?>(leagueDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([LeagueName], result.Select(league => league.Name).ToList());
    }

    /// <summary>
    /// Checks that a new league is given to the write service as a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheDatabaseModel_WhenTheLeagueIsNew()
    {
        List<League> leagues = [CreateLeague()];

        _ = await _service.SaveAllAsync(leagues, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<LeagueDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == LeagueName),
            Arg.Is<IReadOnlyList<LeagueDb>>(toUpdate => toUpdate.Count == 0),
            Arg.Is<IReadOnlyList<LeagueDb>>(toDelete => toDelete.Count == 0),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an imported league is mapped to a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldMapTheImportedLeague_WhenThereIsACallerName()
    {
        var importedData = new ImportedData<League>([CreateLeague()], CalledAtUtc, CallerName);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Is<Func<EntityMapContext, IEnumerable<LeagueDb>>>(mapImportedModels =>
                mapImportedModels(new EntityMapContext()).Single().Name == LeagueName),
            CallerName,
            string.Empty,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Returns a new league.
    /// </summary>
    private static League CreateLeague() =>
        new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = LeagueName, State = TrackingState.New };
}
