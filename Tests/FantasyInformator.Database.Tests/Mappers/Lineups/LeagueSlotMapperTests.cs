using FantasyInformator.Database.Mappers.Lineups;
using FantasyInformator.Database.Models.Lineups;

namespace FantasyInformator.Database.Tests.Mappers.Lineups;

/// <summary>
/// Tests <see cref="LeagueSlotMapper"/>.
/// </summary>
[TestClass]
public class LeagueSlotMapperTests
{
    private LeagueSlotMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new LeagueSlotMapper();

    /// <summary>
    /// Checks that every field of a <see cref="LeagueSlotDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var leagueSlot = SourceFactory.Create<LeagueSlotDb>();

        var result = _mapper.Map(leagueSlot);

        Assert.IsNotNull(result);
        MappedAssert.Equal(leagueSlot, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="LeagueSlotDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<LeagueSlotDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
