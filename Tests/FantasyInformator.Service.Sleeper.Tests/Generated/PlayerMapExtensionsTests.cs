using AutoFixture;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Generated;

/// <summary>
/// Tests the generated Map methods of a player.
/// </summary>
[TestClass]
public class PlayerMapExtensionsTests
{
    /// <summary>
    /// Checks that the player positions have the position and the three fantasy positions of the player.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnPlayerPositions_WhenOnePlayerIsGiven()
    {
        var player = new Fixture().Create<SleeperModels.Player>();

        var result = player.Map();

        Assert.AreSequenceEqual(
            [player.Position!, .. player.FantasyPositions],
            result.Select(playerPosition => playerPosition.Position!.Abbreviation).ToList());
    }
}
