using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Nfl;
using FantasyInformator.Shared.Database;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services.Nfl;

/// <summary>
/// Tests <see cref="SeasonService"/>, with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class SeasonServiceTests(TestContext testContext)
{
    private IDatabaseReadService _databaseReadService = null!;
    private SeasonService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _service = new SeasonService(
            _databaseReadService,
            Substitute.For<IDatabaseWriteService>(),
            Substitute.For<IImportedDataService>());
    }

    /// <summary>
    /// Checks that the season with the biggest year is returned with its week, wherever it is in the list.
    /// </summary>
    [TestMethod]
    public async Task GetCurrentAsync_ShouldReturnTheSeasonWithTheBiggestYear_WhenThereAreMoreSeasons()
    {
        SetSeasonsInDatabase(
        [
            new() { Id = Guid.NewGuid(), Year = 2001, CurrentWeek = 1 },
            new() { Id = Guid.NewGuid(), Year = 2003, CurrentWeek = 3 },
            new() { Id = Guid.NewGuid(), Year = 2002, CurrentWeek = 2 },
        ]);

        var result = await _service.GetCurrentSeasonAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(2003, result.Year);
        Assert.AreEqual(3, result.CurrentWeek);
    }

    /// <summary>
    /// Checks that null is returned when there are no seasons.
    /// </summary>
    [TestMethod]
    public async Task GetCurrentAsync_ShouldReturnNull_WhenThereAreNoSeasons()
    {
        SetSeasonsInDatabase([]);

        var result = await _service.GetCurrentSeasonAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned when the read service gives null.
    /// </summary>
    [TestMethod]
    public async Task GetCurrentAsync_ShouldReturnNull_WhenTheReadFails()
    {
        SetSeasonsInDatabase(null);

        var result = await _service.GetCurrentSeasonAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Lets the read service return these seasons.
    /// </summary>
    private void SetSeasonsInDatabase(List<SeasonDb>? seasonDbs) =>
        _ = _databaseReadService.GetAllAsync<SeasonDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<SeasonDb>?>(seasonDbs));
}
