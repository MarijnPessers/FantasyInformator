using FantasyInformator.Database.Mappers.FantasyTeams;
using FantasyInformator.Database.Models.FantasyTeams;

namespace FantasyInformator.Database.Tests.Mappers.FantasyTeams;

/// <summary>
/// Tests <see cref="FantasyTeamMapper"/>.
/// </summary>
[TestClass]
public class FantasyTeamMapperTests
{
    private FantasyTeamMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new FantasyTeamMapper();

    /// <summary>
    /// Checks that every field of a <see cref="FantasyTeamDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var fantasyTeam = SourceFactory.Create<FantasyTeamDb>();

        var result = _mapper.Map(fantasyTeam);

        Assert.IsNotNull(result);
        MappedAssert.Equal(fantasyTeam, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="FantasyTeamDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<FantasyTeamDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
