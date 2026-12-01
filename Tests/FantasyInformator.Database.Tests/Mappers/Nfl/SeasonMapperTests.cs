using FantasyInformator.Database.Mappers.Nfl;
using FantasyInformator.Database.Models.Nfl;

namespace FantasyInformator.Database.Tests.Mappers.Nfl;

/// <summary>
/// Tests <see cref="SeasonMapper"/>.
/// </summary>
[TestClass]
public class SeasonMapperTests
{
    private SeasonMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new SeasonMapper();

    /// <summary>
    /// Checks that every field of a <see cref="SeasonDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var season = SourceFactory.Create<SeasonDb>();

        var result = _mapper.Map(season);

        Assert.IsNotNull(result);
        MappedAssert.Equal(season, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="SeasonDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<SeasonDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
