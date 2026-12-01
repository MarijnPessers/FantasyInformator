using FantasyInformator.Database.Mappers.Nfl;
using FantasyInformator.Database.Models.Nfl;

namespace FantasyInformator.Database.Tests.Mappers.Nfl;

/// <summary>
/// Tests <see cref="NflTeamMapper"/>.
/// </summary>
[TestClass]
public class NflTeamMapperTests
{
    private NflTeamMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new NflTeamMapper();

    /// <summary>
    /// Checks that every field of a <see cref="NflTeamDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var nflTeam = SourceFactory.Create<NflTeamDb>();

        var result = _mapper.Map(nflTeam);

        Assert.IsNotNull(result);
        MappedAssert.Equal(nflTeam, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="NflTeamDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<NflTeamDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
