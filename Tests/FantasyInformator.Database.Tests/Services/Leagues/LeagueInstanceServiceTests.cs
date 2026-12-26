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
/// Tests the database service for league instances, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class LeagueInstanceServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string LeagueName = "TestLeague";
    private const string PreviousExternalId = "TestPreviousId";
    private const string ImportedExternalId = "TestImportedId";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private ILeagueService _leagueService = null!;
    private LeagueInstanceService _service = null!;
    private League _existingLeague = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses, where every read and save works.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _leagueService = Substitute.For<ILeagueService>();
        _service = new LeagueInstanceService(
            _databaseReadService,
            _databaseWriteService,
            _importedDataService,
            _leagueService);
        _existingLeague = new League
        {
            Id = Guid.NewGuid(),
            ExternalId = PreviousExternalId,
            Name = LeagueName,
            State = TrackingState.Unchanged,
        };

        SetExistingLeagueInstances([]);
        SetExistingLeagues([_existingLeague]);
        SetLeaguesSaved(true);
        _ = _importedDataService.SaveAllAsync(
                Arg.Any<Func<EntityMapContext, IEnumerable<LeagueInstanceDb>>>(),
                CallerName,
                string.Empty,
                CalledAtUtc,
                testContext.CancellationToken)
            .Returns(true);
    }

    /// <summary>
    /// Checks that the league instances in the database are returned as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheLeagueInstancesAsModels_WhenTheDatabaseHasLeagueInstances()
    {
        SetExistingLeagueInstances([CreatePreviousLeagueInstanceDb()]);

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(
            [PreviousExternalId],
            result.Select(leagueInstance => leagueInstance.ExternalId).ToList());
    }

    /// <summary>
    /// Checks that the league of a league instance that continues no existing league is saved as a new one.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldSaveItsOwnLeague_WhenTheSeasonBeforeIsNotInTheDatabase()
    {
        var importedData = CreateImportedData();
        var ownLeague = importedData.Data[0].League;

        var result = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        Assert.IsTrue(result);
        Assert.AreEqual(TrackingState.New, ownLeague!.State);
        _ = await _leagueService.Received(1).SaveAllAsync(
            Arg.Is<IEnumerable<League>>(leagues => leagues.Single() == ownLeague),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that a league instance is saved with the existing league that it continues.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldUseTheExistingLeague_WhenTheSeasonBeforeIsInTheDatabase()
    {
        SetExistingLeagueInstances([CreatePreviousLeagueInstanceDb()]);
        var importedData = CreateImportedData();

        var result = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        Assert.IsTrue(result);
        Assert.AreSame(_existingLeague, importedData.Data[0].League);
    }

    /// <summary>
    /// Checks that nothing is saved when the existing league instances can't be read.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalse_WhenTheReadOfTheLeagueInstancesFails()
    {
        SetExistingLeagueInstances(null);

        await AssertLeagueInstancesNotSavedAsync();
    }

    /// <summary>
    /// Checks that nothing is saved when the existing leagues can't be read.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalse_WhenTheReadOfTheLeaguesFails()
    {
        SetExistingLeagues(null);

        await AssertLeagueInstancesNotSavedAsync();
    }

    /// <summary>
    /// Checks that the league instances aren't saved when their leagues can't be saved.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalse_WhenTheSaveOfTheLeaguesFails()
    {
        SetLeaguesSaved(false);

        await AssertLeagueInstancesNotSavedAsync();
    }

    /// <summary>
    /// Sets the league instances that the read gives, or null for a read that fails.
    /// </summary>
    private void SetExistingLeagueInstances(IEnumerable<LeagueInstanceDb>? leagueInstanceDbs) =>
        _ = _databaseReadService.GetAllAsync<LeagueInstanceDb>(testContext.CancellationToken)
            .Returns(Task.FromResult(leagueInstanceDbs));

    /// <summary>
    /// Sets the leagues that the read gives, or null for a read that fails.
    /// </summary>
    private void SetExistingLeagues(IEnumerable<League>? leagues) =>
        _ = _leagueService.GetAllAsync(testContext.CancellationToken)
            .Returns(Task.FromResult(leagues));

    /// <summary>
    /// Sets whether the save of the leagues works.
    /// </summary>
    private void SetLeaguesSaved(bool isSaved) =>
        _ = _leagueService.SaveAllAsync(Arg.Any<IEnumerable<League>>(), testContext.CancellationToken)
            .Returns(isSaved);

    /// <summary>
    /// Returns the league instance of the season before, in the existing league.
    /// </summary>
    private LeagueInstanceDb CreatePreviousLeagueInstanceDb() =>
        new() { Id = Guid.NewGuid(), ExternalId = PreviousExternalId, LeagueId = _existingLeague.Id };

    /// <summary>
    /// Returns one imported league instance with a league of its own.
    /// </summary>
    private static ImportedData<LeagueInstance> CreateImportedData() =>
        new(
            [
                new LeagueInstance
                {
                    ExternalId = ImportedExternalId,
                    PreviousExternalId = PreviousExternalId,
                    League = new League { ExternalId = ImportedExternalId, Name = LeagueName },
                },
            ],
            CalledAtUtc,
            CallerName);

    /// <summary>
    /// Checks that a save returns false and doesn't save the league instances.
    /// </summary>
    private async Task AssertLeagueInstancesNotSavedAsync()
    {
        var result = await _service.SaveAllAsync(CreateImportedData(), testContext.CancellationToken);

        Assert.IsFalse(result);
        _ = await _importedDataService.DidNotReceiveWithAnyArgs()
            .SaveAllAsync<LeagueInstanceDb>(default!, default!, default!, default, default);
    }
}
