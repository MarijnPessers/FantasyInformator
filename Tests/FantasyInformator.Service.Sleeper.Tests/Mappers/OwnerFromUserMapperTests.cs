using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="OwnerFromUserMapper"/>.
/// </summary>
[TestClass]
public class OwnerFromUserMapperTests
{
    private Fixture _fixture = null!;
    private OwnerFromUserMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new OwnerFromUserMapper();
    }

    /// <summary>
    /// Checks that the user id and display name of a user are copied into the owner.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdAndName_WhenUserIsGiven()
    {
        var user = _fixture.Create<SleeperModels.User>();

        var result = _mapper.Map(user);

        Assert.AreEqual(user.UserId, result.ExternalId);
        Assert.AreEqual(user.DisplayName, result.Name);
    }

    /// <summary>
    /// Checks that a user with an empty user id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenUserIdIsEmpty()
    {
        var user = _fixture.Create<SleeperModels.User>();
        user.UserId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(user));
    }
}
