using FantasyInformator.Database.Mappers.Administration;
using FantasyInformator.Database.Models.Administration;

namespace FantasyInformator.Database.Tests.Mappers.Administration;

/// <summary>
/// Tests <see cref="LastApiCallMapper"/>.
/// </summary>
[TestClass]
public class LastApiCallMapperTests
{
    /// <summary>
    /// Checks that every field of a <see cref="LastApiCallDb"/> is copied.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapAllFieldsAndNavigationProperties_WhenDatabaseModelIsGiven()
    {
        var lastApiCall = SourceFactory.Create<LastApiCallDb>();

        var result = LastApiCallMapper.Map(lastApiCall);

        Assert.IsNotNull(result);
        MappedAssert.Equal(lastApiCall, result);
    }

    /// <summary>
    /// Checks that null gives null.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnNull_WhenModelIsNull()
    {
        var result = LastApiCallMapper.Map(null);

        Assert.IsNull(result);
    }
}
