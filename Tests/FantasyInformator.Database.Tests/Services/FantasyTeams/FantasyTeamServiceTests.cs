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
/// Tests the database service for fantasy teams, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class FantasyTeamServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string FantasyTeamName = "TestFantasyTeam";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IImportedDataService _importedDataService = null!;
    private FantasyTeamService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _importedDataService = Substitute.For<IImportedDataService>();
        _service = new FantasyTeamService(_databaseReadService, _databaseWriteService, _importedDataService);
    }

    /// <summary>
    /// Checks that the fantasy teams in the database are returned as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheFantasyTeamsAsModels_WhenTheDatabaseHasFantasyTeams()
    {
        List<FantasyTeamDb> fantasyTeamDbs =
        [
            new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = FantasyTeamName },
        ];
        _ = _databaseReadService.GetAllAsync<FantasyTeamDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<FantasyTeamDb>?>(fantasyTeamDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([FantasyTeamName], result.Select(fantasyTeam => fantasyTeam.Name).ToList());
    }

    /// <summary>
    /// Checks that a new fantasy team is given to the write service as a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheDatabaseModel_WhenTheFantasyTeamIsNew()
    {
        List<FantasyTeam> fantasyTeams = [CreateFantasyTeam()];

        _ = await _service.SaveAllAsync(fantasyTeams, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<FantasyTeamDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == FantasyTeamName),
            Arg.Is<IReadOnlyList<FantasyTeamDb>>(toUpdate => toUpdate.Count == 0),
            Arg.Is<IReadOnlyList<FantasyTeamDb>>(toDelete => toDelete.Count == 0),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that an imported fantasy team is mapped to a database model.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldMapTheImportedFantasyTeam_WhenThereIsACallerName()
    {
        var importedData = new ImportedData<FantasyTeam>([CreateFantasyTeam()], CalledAtUtc, CallerName);

        _ = await _service.SaveAllAsync(importedData, testContext.CancellationToken);

        _ = await _importedDataService.Received(1).SaveAllAsync(
            Arg.Is<Func<EntityMapContext, IEnumerable<FantasyTeamDb>>>(mapImportedModels =>
                mapImportedModels(new EntityMapContext()).Single().Name == FantasyTeamName),
            CallerName,
            string.Empty,
            CalledAtUtc,
            testContext.CancellationToken);
    }

    /// <summary>
    /// Returns a new fantasy team.
    /// </summary>
    private static FantasyTeam CreateFantasyTeam() =>
        new()
        {
            Id = Guid.NewGuid(),
            ExternalId = "TestExternalId",
            Name = FantasyTeamName,
            State = TrackingState.New,
        };
}
