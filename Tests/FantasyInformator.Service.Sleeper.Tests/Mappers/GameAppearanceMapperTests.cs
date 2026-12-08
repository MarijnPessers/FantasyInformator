using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="GameAppearanceMapper"/>.
/// </summary>
[TestClass]
public class GameAppearanceMapperTests
{
    private Fixture _fixture = null!;
    private GameAppearanceMapper _mapper = null!;
    private SleeperModels.Game _game = null!;

    /// <summary>
    /// Makes the Fixture, the mapper and a game with a home and an away team.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new GameAppearanceMapper();
        _game = new SleeperModels.Game
        {
            GameId = _fixture.Create<string>(),
            Home = _fixture.Create<string>(),
            Away = _fixture.Create<string>(),
        };
    }

    /// <summary>
    /// Checks that a stat line of the home team gives a home game, with the player id and game id copied.
    /// </summary>
    [TestMethod]
    public void Map_ShouldSetIsHomeToTrue_WhenTeamIsHomeTeam()
    {
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.Team = _game.Home;

        var result = _mapper.Map((statLine, _game));

        Assert.IsTrue(result.IsHome);
        Assert.AreEqual(statLine.PlayerId, result.Player!.ExternalId);
        Assert.AreEqual(statLine.GameId, result.Game!.ExternalId);
    }

    /// <summary>
    /// Checks that a stat line of the away team gives an away game.
    /// </summary>
    [TestMethod]
    public void Map_ShouldSetIsHomeToFalse_WhenTeamIsAwayTeam()
    {
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.Team = _game.Away;

        var result = _mapper.Map((statLine, _game));

        Assert.IsFalse(result.IsHome);
    }

    /// <summary>
    /// Checks that a stat line with an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.PlayerId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((statLine, _game)));
    }
}
