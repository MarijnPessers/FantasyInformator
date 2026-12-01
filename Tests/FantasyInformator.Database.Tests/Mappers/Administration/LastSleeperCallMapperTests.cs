using FantasyInformator.Database.Mappers.Administration;
using FantasyInformator.Database.Models.Administration;

namespace FantasyInformator.Database.Tests.Mappers.Administration;

/// <summary>
/// Tests <see cref="LastSleeperCallMapper"/>.
/// </summary>
[TestClass]
public class LastSleeperCallMapperTests
{
    /// <summary>
    /// Checks that every field of a <see cref="LastSleeperCallDb"/> is copied.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndLinks_WhenDatabaseModelIsGiven()
    {
        var lastSleeperCall = SourceFactory.Create<LastSleeperCallDb>();

        var result = LastSleeperCallMapper.Map(lastSleeperCall);

        Assert.IsNotNull(result);
        MappedAssert.Equal(lastSleeperCall, result);
    }

    /// <summary>
    /// Checks that null gives null.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnNull_WhenModelIsNull()
    {
        var result = LastSleeperCallMapper.Map(null);

        Assert.IsNull(result);
    }
}
