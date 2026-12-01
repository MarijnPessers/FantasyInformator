using FantasyInformator.Database.Mappers.Scoring;
using FantasyInformator.Database.Models.Scoring;

namespace FantasyInformator.Database.Tests.Mappers.Scoring;

/// <summary>
/// Tests <see cref="PlayerSeasonStatsMapper"/>.
/// </summary>
[TestClass]
public class PlayerSeasonStatsMapperTests
{
    private PlayerSeasonStatsMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new PlayerSeasonStatsMapper();

    /// <summary>
    /// Checks that every field of a <see cref="PlayerSeasonStatsDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var playerSeasonStats = SourceFactory.Create<PlayerSeasonStatsDb>();

        var result = _mapper.Map(playerSeasonStats);

        Assert.IsNotNull(result);
        MappedAssert.Equal(playerSeasonStats, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="PlayerSeasonStatsDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<PlayerSeasonStatsDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
