using FantasyInformator.Database.Mappers.Leagues;
using FantasyInformator.Database.Models.Leagues;

namespace FantasyInformator.Database.Tests.Mappers.Leagues;

/// <summary>
/// Tests <see cref="LeagueMapper"/>.
/// </summary>
[TestClass]
public class LeagueMapperTests
{
    private LeagueMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new LeagueMapper();

    /// <summary>
    /// Checks that every field of a <see cref="LeagueDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var league = SourceFactory.Create<LeagueDb>();

        var result = _mapper.Map(league);

        Assert.IsNotNull(result);
        MappedAssert.Equal(league, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="LeagueDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<LeagueDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
