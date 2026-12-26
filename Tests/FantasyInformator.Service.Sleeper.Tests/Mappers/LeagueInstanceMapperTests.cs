using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="LeagueInstanceMapper"/>.
/// </summary>
[TestClass]
public class LeagueInstanceMapperTests
{
    private Fixture _fixture = null!;
    private LeagueInstanceMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new LeagueInstanceMapper();
    }

    /// <summary>
    /// Checks that the league id and the previous league id are copied and the season "2025" becomes the year 2025.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdsAndSeasonYear_WhenLeagueIsGiven()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Season = "2025";

        var result = _mapper.Map(league);

        Assert.AreEqual(league.LeagueId, result.ExternalId);
        Assert.AreEqual(league.PreviousLeagueId, result.PreviousExternalId);
        Assert.AreEqual(2025, result.Season!.Year);
    }

    /// <summary>
    /// Checks that a season that is not a number throws a <see cref="FormatException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenSeasonIsNotANumber()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Season = _fixture.Create<string>();

        _ = Assert.ThrowsExactly<FormatException>(() => _mapper.Map(league));
    }

    /// <summary>
    /// Checks that an empty league id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenLeagueIdIsEmpty()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.LeagueId = string.Empty;
        league.Season = "2025";

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(league));
    }
}
