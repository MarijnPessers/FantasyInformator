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

    private ImportedData<Season> _fetchedSeasons = null!;
    private ISleeperNflService _sleeperNflService = null!;
    private IDatabaseSeasonService _databaseSeasonService = null!;
    private SeasonLogic _logic = null!;

    /// <summary>
    /// Makes the logic with a stand-in for each service it uses, and fetched data of one season.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _fetchedSeasons = new ImportedData<Season>(
            [new Season { Year = 2002, CurrentWeek = 2 }],
            fixture.Create<DateTime>(),
            CallerName);
        _sleeperNflService = Substitute.For<ISleeperNflService>();
        _databaseSeasonService = Substitute.For<IDatabaseSeasonService>();
        _logic = new SeasonLogic(_sleeperNflService, _databaseSeasonService);
    }

    /// <summary>
    /// Checks that the logic saves the fetched season and returns the result of the save.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task FetchSeasonAsync_ShouldReturnSaveResult_WhenSeasonIsFetched(bool saveResult)
    {
        SetFetchResult(_fetchedSeasons);
        _ = _databaseSeasonService.SaveAllAsync(_fetchedSeasons, testContext.CancellationToken)
            .Returns(saveResult);

        var result = await _logic.FetchSeasonAsync(testContext.CancellationToken);

        Assert.AreEqual(saveResult, result);
        _ = await _databaseSeasonService.Received(1).SaveAllAsync(_fetchedSeasons, testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the logic returns false and saves nothing when the fetch returns null.
    /// </summary>
    [TestMethod]
    public async Task FetchSeasonAsync_ShouldReturnFalseWithoutSaving_WhenFetchReturnsNull()
    {
        SetFetchResult(null);

        var result = await _logic.FetchSeasonAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
        await CheckNothingIsSavedAsync();
    }

    /// <summary>
    /// Checks that the logic returns false and saves nothing when the fetched data holds no season.
    /// </summary>
    [TestMethod]
    public async Task FetchSeasonAsync_ShouldReturnFalseWithoutSaving_WhenFetchedDataIsEmpty()
    {
        SetFetchResult(_fetchedSeasons with { Data = [] });

        var result = await _logic.FetchSeasonAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
        await CheckNothingIsSavedAsync();
    }

    /// <summary>
    /// Checks that the logic returns the saved season without fetching.
    /// </summary>
    [TestMethod]
    public async Task GetSeasonAsync_ShouldReturnSavedSeasonWithoutFetching_WhenSeasonIsSaved()
    {
        var savedSeason = new Season { Year = 2001, CurrentWeek = 1 };
        _ = _databaseSeasonService.GetCurrentAsync(testContext.CancellationToken).Returns(savedSeason);

        var result = await _logic.GetSeasonAsync(testContext.CancellationToken);

        Assert.AreSame(savedSeason, result);
        _ = await _sleeperNflService.DidNotReceive().GetStateAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the logic returns null when no season is saved.
    /// </summary>
    [TestMethod]
    public async Task GetSeasonAsync_ShouldReturnNull_WhenNoSeasonIsSaved()
    {
        _ = _databaseSeasonService.GetCurrentAsync(testContext.CancellationToken).Returns((Season?)null);

        var result = await _logic.GetSeasonAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Lets the fetch return <paramref name="fetchedSeasons"/>.
    /// </summary>
    private void SetFetchResult(ImportedData<Season>? fetchedSeasons) =>
        _ = _sleeperNflService.GetStateAsync(testContext.CancellationToken).Returns(fetchedSeasons);

    /// <summary>
    /// Checks that no season is saved.
    /// </summary>
    private async Task CheckNothingIsSavedAsync() =>
        _ = await _databaseSeasonService.DidNotReceive().SaveAllAsync(
            Arg.Any<ImportedData<Season>>(),
            Arg.Any<CancellationToken>());
}
