using FantasyInformator.Database.Mappers.FantasyTeams;
using FantasyInformator.Database.Models.FantasyTeams;

namespace FantasyInformator.Database.Tests.Mappers.FantasyTeams;

/// <summary>
/// Tests <see cref="RosteredPlayerMapper"/>.
/// </summary>
[TestClass]
public class RosteredPlayerMapperTests
{
    private RosteredPlayerMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new RosteredPlayerMapper();

    /// <summary>
    /// Checks that every field of a <see cref="RosteredPlayerDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var rosteredPlayer = SourceFactory.Create<RosteredPlayerDb>();

        var result = _mapper.Map(rosteredPlayer);

        Assert.IsNotNull(result);
        MappedAssert.Equal(rosteredPlayer, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="RosteredPlayerDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<RosteredPlayerDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
