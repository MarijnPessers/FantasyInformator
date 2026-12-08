using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="SeasonMapper"/>.
/// </summary>
[TestClass]
public class SeasonMapperTests
{
    private Fixture _fixture = null!;
    private SeasonMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new SeasonMapper();
    }

    /// <summary>
    /// Checks that the season "2025" becomes the year 2025 and the week is copied as the current week.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapYearAndCurrentWeek_WhenStateIsGiven()
    {
        var state = new SleeperModels.State { Season = "2025", Week = _fixture.Create<int>() };

        var result = _mapper.Map(state);

        Assert.AreEqual(2025, result.Year);
        Assert.AreEqual(state.Week, result.CurrentWeek);
    }

    /// <summary>
    /// Checks that a season that is not a number throws a <see cref="FormatException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenSeasonIsNotANumber()
    {
        var state = new SleeperModels.State { Season = _fixture.Create<string>() };

        _ = Assert.ThrowsExactly<FormatException>(() => _mapper.Map(state));
    }
}
