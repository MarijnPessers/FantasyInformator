using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="GameMapper"/>.
/// </summary>
[TestClass]
public class GameMapperTests
{
    private Fixture _fixture = null!;
    private GameMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new GameMapper();
    }

    /// <summary>
    /// Checks that the game id, week and teams are copied, and the date 7 September 2025 becomes a kickoff at
    /// midnight UTC.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdWeekTeamsAndKickoffAtMidnightUtc_WhenGameIsGiven()
    {
        var game = new SleeperModels.Game
        {
            GameId = _fixture.Create<string>(),
            Week = _fixture.Create<int>(),
            Date = new DateOnly(2025, 9, 7),
            Home = _fixture.Create<string>(),
            Away = _fixture.Create<string>(),
        };

        var result = _mapper.Map(game);

        Assert.AreEqual(game.GameId, result.ExternalId);
        Assert.AreEqual(game.Week, result.Week);
        Assert.AreEqual(new DateTime(2025, 9, 7, 0, 0, 0, DateTimeKind.Utc), result.KickoffUtc);
        Assert.AreEqual(game.Home, result.HomeNflTeam!.ExternalId);
        Assert.AreEqual(game.Away, result.AwayNflTeam!.ExternalId);
    }

    /// <summary>
    /// Checks that an empty home team throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenHomeTeamIsEmpty()
    {
        var game = new SleeperModels.Game { Home = string.Empty, Away = _fixture.Create<string>() };

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(game));
    }

    /// <summary>
    /// Checks that an empty away team throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenAwayTeamIsEmpty()
    {
        var game = new SleeperModels.Game { Home = _fixture.Create<string>(), Away = string.Empty };

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(game));
    }
}
