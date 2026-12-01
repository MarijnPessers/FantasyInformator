using FantasyInformator.Database.Mappers.Players;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Tests.Mappers.Players;

/// <summary>
/// Tests <see cref="PlayerMapper"/>.
/// </summary>
[TestClass]
public class PlayerMapperTests
{
    private PlayerMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new PlayerMapper();

    /// <summary>
    /// Checks that every field of a <see cref="PlayerDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var player = SourceFactory.Create<PlayerDb>();

        var result = _mapper.Map(player);

        Assert.IsNotNull(result);
        MappedAssert.Equal(player, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="PlayerDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<PlayerDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
