using FantasyInformator.Database.Mappers.FantasyTeams;
using FantasyInformator.Database.Models.FantasyTeams;

namespace FantasyInformator.Database.Tests.Mappers.FantasyTeams;

/// <summary>
/// Tests <see cref="OwnerMapper"/>.
/// </summary>
[TestClass]
public class OwnerMapperTests
{
    private OwnerMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _mapper = new OwnerMapper();

    /// <summary>
    /// Checks that every field of a <see cref="OwnerDb"/>, and of each of its children, is copied into the model.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenDatabaseModelIsGiven()
    {
        var owner = SourceFactory.Create<OwnerDb>();

        var result = _mapper.Map(owner);

        Assert.IsNotNull(result);
        MappedAssert.Equal(owner, result);
    }

    /// <summary>
    /// Checks that every field of a model, and of each of its children, is copied into a <see cref="OwnerDb"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndChildren_WhenApplicationModelIsGiven()
    {
        var model = _mapper.Map(SourceFactory.Create<OwnerDb>());

        var result = _mapper.Map(model);

        MappedAssert.Equal(result, model);
    }
}
