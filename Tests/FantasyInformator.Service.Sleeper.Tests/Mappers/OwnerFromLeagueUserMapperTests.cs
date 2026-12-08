using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="OwnerFromLeagueUserMapper"/>.
/// </summary>
[TestClass]
public class OwnerFromLeagueUserMapperTests
{
    private Fixture _fixture = null!;
    private OwnerFromLeagueUserMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new OwnerFromLeagueUserMapper();
    }

    /// <summary>
    /// Checks that the user id and display name of a league user are copied into the owner.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdAndName_WhenLeagueUserIsGiven()
    {
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();

        var result = _mapper.Map(leagueUser);

        Assert.AreEqual(leagueUser.UserId, result.ExternalId);
        Assert.AreEqual(leagueUser.DisplayName, result.Name);
    }

    /// <summary>
    /// Checks that a league user with an empty user id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenLeagueUserIdIsEmpty()
    {
        var leagueUser = _fixture.Create<SleeperModels.LeagueUser>();
        leagueUser.UserId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(leagueUser));
    }
}
