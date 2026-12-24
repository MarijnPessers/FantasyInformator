using AutoFixture;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;
using IDatabaseSeasonService = FantasyInformator.Database.Services.Nfl.ISeasonService;
using ISleeperNflService = FantasyInformator.Service.Sleeper.Services.INflService;

namespace FantasyInformator.Logic.Tests.Services.Nfl;

/// <summary>
/// Tests <see cref="SeasonLogic"/>.
/// </summary>
[TestClass]
public sealed class SeasonLogicTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private ImportedData<Season> _importedSeasons = null!;
    private ISleeperNflService _sleeperNflService = null!;
    private IDatabaseSeasonService _databaseSeasonService = null!;
    private SeasonLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in for each service it uses, and imported data of one season.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _importedSeasons = new ImportedData<Season>(
            [new Season { Year = 2002, CurrentWeek = 2 }],
            fixture.Create<DateTime>(),
            CallerName);
        _sleeperNflService = Substitute.For<ISleeperNflService>();
        _databaseSeasonService = Substitute.For<IDatabaseSeasonService>();
        _logic = new SeasonLogic(_sleeperNflService, _databaseSeasonService);
    }

    /// <summary>
    /// Checks that the logic saves the imported season and returns the result of the save.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task ImportSeasonAsync_ShouldReturnSaveResult_WhenSeasonIsImported(bool saveResult)
    {
        SetImportResult(_importedSeasons);
        _ = _databaseSeasonService.SaveAllAsync(_importedSeasons, testContext.CancellationToken)
            .Returns(saveResult);

        var result = await _logic.ImportSeasonAsync(testContext.CancellationToken);

        Assert.AreEqual(saveResult, result);
        _ = await _databaseSeasonService.Received(1).SaveAllAsync(_importedSeasons, testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the logic returns false and saves nothing when the import returns null.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAsync_ShouldReturnFalseWithoutSaving_WhenImportReturnsNull()
    {
        SetImportResult(null);

        var result = await _logic.ImportSeasonAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
        await CheckNothingIsSavedAsync();
    }

    /// <summary>
    /// Checks that the logic returns false and saves nothing when the imported data holds no season.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAsync_ShouldReturnFalseWithoutSaving_WhenImportedDataIsEmpty()
    {
        SetImportResult(_importedSeasons with { Data = [] });

        var result = await _logic.ImportSeasonAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
        await CheckNothingIsSavedAsync();
    }

    /// <summary>
    /// Checks that the logic returns the saved season without importing.
    /// </summary>
    [TestMethod]
    public async Task GetSeasonAsync_ShouldReturnSavedSeasonWithoutImporting_WhenSeasonIsSaved()
    {
        var savedSeason = new Season { Year = 2001, CurrentWeek = 1 };
        _ = _databaseSeasonService.GetCurrentSeasonAsync(testContext.CancellationToken).Returns(savedSeason);

        var result = await _logic.GetCurrentSeasonAsync(testContext.CancellationToken);

        Assert.AreSame(savedSeason, result);
        _ = await _sleeperNflService.DidNotReceive().GetStateAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the logic returns null when no season is saved.
    /// </summary>
    [TestMethod]
    public async Task GetSeasonAsync_ShouldReturnNull_WhenNoSeasonIsSaved()
    {
        _ = _databaseSeasonService.GetCurrentSeasonAsync(testContext.CancellationToken).Returns((Season?)null);

        var result = await _logic.GetCurrentSeasonAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the logic returns every saved season.
    /// </summary>
    [TestMethod]
    public async Task GetAllSeasonsAsync_ShouldReturnAllSeasons_WhenSeasonsAreSaved()
    {
        List<Season> savedSeasons = [new() { Year = 2001 }, new() { Year = 2002 }, new() { Year = 2003 }];
        _ = _databaseSeasonService.GetAllAsync(testContext.CancellationToken).Returns(savedSeasons);

        var result = await _logic.GetAllSeasonsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(savedSeasons, result);
    }

    /// <summary>
    /// Checks that the logic returns null when the read fails.
    /// </summary>
    [TestMethod]
    public async Task GetAllSeasonsAsync_ShouldReturnNull_WhenTheReadFails()
    {
        _ = _databaseSeasonService.GetAllAsync(testContext.CancellationToken).Returns((IEnumerable<Season>?)null);

        var result = await _logic.GetAllSeasonsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Lets the import return <paramref name="importedSeasons"/>.
    /// </summary>
    private void SetImportResult(ImportedData<Season>? importedSeasons) =>
        _ = _sleeperNflService.GetStateAsync(testContext.CancellationToken).Returns(importedSeasons);

    /// <summary>
    /// Checks that no season is saved.
    /// </summary>
    private async Task CheckNothingIsSavedAsync() =>
        _ = await _databaseSeasonService.DidNotReceive().SaveAllAsync(
            Arg.Any<ImportedData<Season>>(),
            Arg.Any<CancellationToken>());
}
