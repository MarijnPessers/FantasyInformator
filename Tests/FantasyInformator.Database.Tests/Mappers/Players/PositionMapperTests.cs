using FantasyInformator.Database.Mappers.Players;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Tests.Mappers.Players;

/// <summary>
/// Tests <see cref="PositionMapper"/>.
/// </summary>
[TestClass]
public class PositionMapperTests
{
    private PositionMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new PositionMapper();

    /// <summary>
    /// Checks that every field of a <see cref="PositionDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var position = SourceFactory.Create<PositionDb>();

        var result = _mapper.Map(position);

        Assert.IsNotNull(result);
        MappedAssert.Equal(position, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="PositionDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<PositionDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
