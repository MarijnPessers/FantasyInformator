using FantasyInformator.Database.Mappers.Players;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Tests.Mappers.Players;

/// <summary>
/// Tests <see cref="PlayerPositionMapper"/>.
/// </summary>
[TestClass]
public class PlayerPositionMapperTests
{
    private PlayerPositionMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new PlayerPositionMapper();

    /// <summary>
    /// Checks that every field of a <see cref="PlayerPositionDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var playerPosition = SourceFactory.Create<PlayerPositionDb>();

        var result = _mapper.Map(playerPosition);

        Assert.IsNotNull(result);
        MappedAssert.Equal(playerPosition, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="PlayerPositionDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<PlayerPositionDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
