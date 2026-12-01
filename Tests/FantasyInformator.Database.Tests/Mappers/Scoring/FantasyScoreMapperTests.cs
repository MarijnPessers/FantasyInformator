using FantasyInformator.Database.Mappers.Scoring;
using FantasyInformator.Database.Models.Scoring;

namespace FantasyInformator.Database.Tests.Mappers.Scoring;

/// <summary>
/// Tests <see cref="FantasyScoreMapper"/>.
/// </summary>
[TestClass]
public class FantasyScoreMapperTests
{
    private FantasyScoreMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new FantasyScoreMapper();

    /// <summary>
    /// Checks that every field of a <see cref="FantasyScoreDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var fantasyScore = SourceFactory.Create<FantasyScoreDb>();

        var result = _mapper.Map(fantasyScore);

        Assert.IsNotNull(result);
        MappedAssert.Equal(fantasyScore, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="FantasyScoreDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<FantasyScoreDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
