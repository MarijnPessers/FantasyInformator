using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Nfl;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services.Nfl;

/// <summary>
/// Tests the database service for seasons, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class SeasonServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const int SeasonYear = 2098;

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private SeasonService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _service = new SeasonService(_databaseReadService, _databaseWriteService, _importedDataService);
    }

    /// <summary>
    /// Checks that the seasons in the database are returned as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheSeasonsAsModels_WhenTheDatabaseHasSeasons()
    {
        List<SeasonDb> seasonDbs = [new() { Id = Guid.NewGuid(), Year = SeasonYear }];
        _ = _databaseReadService.GetAllAsync<SeasonDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<SeasonDb>?>(seasonDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([SeasonYear], result.Select(season => season.Year).ToList());
    }

    /// <summary>
    /// Checks that a new season is given to the write service as a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheDatabaseModel_WhenTheSeasonIsNew()
    {
        List<Season> seasons = [CreateSeason()];

        _ = await _service.SaveAllAsync(seasons, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<SeasonDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Year == SeasonYear),
            Arg.Is<IReadOnlyList<SeasonDb>>(toUpdate => toUpdate.Count == 0),
            Arg.Is<IReadOnlyList<SeasonDb>>(toDelete => toDelete.Count == 0),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an imported season is mapped to a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldMapTheImportedSeason_WhenThereIsACallerName()
    {
        var importedData = new ImportedData<Season>([CreateSeason()], CalledAtUtc, CallerName);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Is<Func<EntityMapContext, IEnumerable<SeasonDb>>>(mapImportedModels =>
                mapImportedModels(new EntityMapContext()).Single().Year == SeasonYear),
            CallerName,
            string.Empty,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Returns a new season.
    /// </summary>
    private static Season CreateSeason() =>
        new() { Id = Guid.NewGuid(), Year = SeasonYear, State = TrackingState.New };
}
