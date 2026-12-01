using FantasyInformator.Database.Mappers.Players;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Tests.Mappers.Players;

/// <summary>
/// Tests <see cref="GameAppearanceMapper"/>.
/// </summary>
[TestClass]
public class GameAppearanceMapperTests
{
    private GameAppearanceMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new GameAppearanceMapper();

    /// <summary>
    /// Checks that every field of a <see cref="GameAppearanceDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var gameAppearance = SourceFactory.Create<GameAppearanceDb>();

        var result = _mapper.Map(gameAppearance);

        Assert.IsNotNull(result);
        MappedAssert.Equal(gameAppearance, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="GameAppearanceDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<GameAppearanceDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
