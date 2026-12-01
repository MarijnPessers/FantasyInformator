using FantasyInformator.Database.Mappers.Lineups;
using FantasyInformator.Database.Models.Lineups;

namespace FantasyInformator.Database.Tests.Mappers.Lineups;

/// <summary>
/// Tests <see cref="SlotEligibilityMapper"/>.
/// </summary>
[TestClass]
public class SlotEligibilityMapperTests
{
    private SlotEligibilityMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new SlotEligibilityMapper();

    /// <summary>
    /// Checks that every field of a <see cref="SlotEligibilityDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var slotEligibility = SourceFactory.Create<SlotEligibilityDb>();

        var result = _mapper.Map(slotEligibility);

        Assert.IsNotNull(result);
        MappedAssert.Equal(slotEligibility, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="SlotEligibilityDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<SlotEligibilityDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
