using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="LeagueMapper"/>.
/// </summary>
[TestClass]
public class LeagueMapperTests
{
    private Fixture _fixture = null!;
    private LeagueMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new LeagueMapper();
    }

    /// <summary>
    /// Checks that the league id and the name of the league are copied.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdAndName_WhenLeagueIsGiven()
    {
        var league = _fixture.Create<SleeperModels.League>();

        var result = _mapper.Map(league);

        Assert.AreEqual(league.LeagueId, result.ExternalId);
        Assert.AreEqual(league.Name, result.Name);
    }

    /// <summary>
    /// Checks that an empty league id throws an exception.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenLeagueIdIsEmpty()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.LeagueId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(league));
    }

    /// <summary>
    /// Checks that an empty league name throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenNameIsEmpty()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Name = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(league));
    }
}
