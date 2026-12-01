using FantasyInformator.Database.Mappers.Lineups;
using FantasyInformator.Database.Models.Lineups;

namespace FantasyInformator.Database.Tests.Mappers.Lineups;

/// <summary>
/// Tests <see cref="SlotMapper"/>.
/// </summary>
[TestClass]
public class SlotMapperTests
{
    private SlotMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new SlotMapper();

    /// <summary>
    /// Checks that every field of a <see cref="SlotDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var slot = SourceFactory.Create<SlotDb>();

        var result = _mapper.Map(slot);

        Assert.IsNotNull(result);
        MappedAssert.Equal(slot, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="SlotDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<SlotDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
