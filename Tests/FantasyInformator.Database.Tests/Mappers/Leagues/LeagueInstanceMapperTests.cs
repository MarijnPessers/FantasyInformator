using FantasyInformator.Database.Mappers.Leagues;
using FantasyInformator.Database.Models.Leagues;

namespace FantasyInformator.Database.Tests.Mappers.Leagues;

/// <summary>
/// Tests <see cref="LeagueInstanceMapper"/>.
/// </summary>
[TestClass]
public class LeagueInstanceMapperTests
{
    private LeagueInstanceMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new LeagueInstanceMapper();

    /// <summary>
    /// Checks that every field of a <see cref="LeagueInstanceDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var leagueInstance = SourceFactory.Create<LeagueInstanceDb>();

        var result = _mapper.Map(leagueInstance);

        Assert.IsNotNull(result);
        MappedAssert.Equal(leagueInstance, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="LeagueInstanceDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<LeagueInstanceDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
