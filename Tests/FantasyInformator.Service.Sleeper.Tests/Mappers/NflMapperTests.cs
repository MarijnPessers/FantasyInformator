using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="NflMapper"/>.
/// </summary>
[TestClass]
public class NflMapperTests
{
    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the season "2025" becomes the year 2025 and the week is copied as the current week.
    /// </summary>
    [TestMethod]
    public void ToSeason_ShouldMapYearAndCurrentWeek_WhenStateIsGiven()
    {
        var state = new SleeperModels.State { Season = "2025", Week = _fixture.Create<int>() };

        var result = NflMapper.ToSeason(state);

        Assert.AreEqual(2025, result.Year);
        Assert.AreEqual(state.Week, result.CurrentWeek);
    }

    /// <summary>
    /// Checks that a season that is not a number throws a <see cref="FormatException"/>.
    /// </summary>
    [TestMethod]
    public void ToSeason_ShouldThrow_WhenSeasonIsNotANumber()
    {
        var state = new SleeperModels.State { Season = _fixture.Create<string>() };

        _ = Assert.ThrowsExactly<FormatException>(() => NflMapper.ToSeason(state));
    }

    /// <summary>
    /// Checks that the game id, week and teams are copied, and the date 7 September 2025 becomes a kickoff at
    /// midnight UTC.
    /// </summary>
    [TestMethod]
    public void ToGame_ShouldMapExternalIdWeekTeamsAndKickoffAtMidnightUtc_WhenGameIsGiven()
    {
        var game = new SleeperModels.Game
        {
            GameId = _fixture.Create<string>(),
            Week = _fixture.Create<int>(),
            Date = new DateOnly(2025, 9, 7),
            Home = _fixture.Create<string>(),
            Away = _fixture.Create<string>(),
        };

        var result = NflMapper.ToGame(game);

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
    public void ToGame_ShouldThrow_WhenHomeTeamIsEmpty()
    {
        var game = new SleeperModels.Game { Home = string.Empty, Away = _fixture.Create<string>() };

        _ = Assert.ThrowsExactly<ArgumentException>(() => NflMapper.ToGame(game));
    }

    /// <summary>
    /// Checks that an empty away team throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToGame_ShouldThrow_WhenAwayTeamIsEmpty()
    {
        var game = new SleeperModels.Game { Home = _fixture.Create<string>(), Away = string.Empty };

        _ = Assert.ThrowsExactly<ArgumentException>(() => NflMapper.ToGame(game));
    }
}
