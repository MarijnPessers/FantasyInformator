using AutoFixture;
using NflverseModels = FantasyInformator.Service.Nflverse.Services.Models;

namespace FantasyInformator.Service.Nflverse.Tests.Generated;

/// <summary>
/// Tests <see cref="GameMapExtensions"/>.
/// </summary>
[TestClass]
public class GameMapExtensionsTests
{
    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _fixture = new Fixture();

    /// <summary>
    /// Checks that the returned game has the week of the given game.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnGame_WhenOneGameIsGiven()
    {
        var game = CreateGame();

        var result = game.Map();

        Assert.AreEqual(game.Week, result.Week);
    }

    /// <summary>
    /// Checks that the returned games have the weeks of the three given games, in the same order.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnGames_WhenThreeGamesAreGiven()
    {
        List<NflverseModels.Game> games = [CreateGame(), CreateGame(), CreateGame()];

        var result = games.Map();

        Assert.AreSequenceEqual(games.Select(x => x.Week).ToList(), [.. result.Select(x => x.Week)]);
    }

    /// <summary>
    /// Checks that the out parameter gets a game with the week of the given game.
    /// </summary>
    [TestMethod]
    public void Map_ShouldFillOutParameter_WhenOneGameIsGiven()
    {
        var game = CreateGame();

        game.Map(out var result);

        Assert.AreEqual(game.Week, result.Week);
    }

    /// <summary>
    /// Checks that the out parameter gets games with the weeks of the three given games, in the same order.
    /// </summary>
    [TestMethod]
    public void Map_ShouldFillOutParameter_WhenThreeGamesAreGiven()
    {
        List<NflverseModels.Game> games = [CreateGame(), CreateGame(), CreateGame()];

        games.Map(out var result);

        Assert.AreSequenceEqual(games.Select(x => x.Week).ToList(), [.. result.Select(x => x.Week)]);
    }

    /// <summary>
    /// Makes a game with a made-up week and team codes.
    /// </summary>
    private NflverseModels.Game CreateGame() =>
        new()
        {
            Week = _fixture.Create<int>(),
            Gameday = new DateOnly(2025, 9, 7),
            Gametime = new TimeOnly(13, 0),
            HomeTeam = _fixture.Create<string>(),
            AwayTeam = _fixture.Create<string>(),
        };
}
