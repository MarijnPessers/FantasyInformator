using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a matchup.
/// </summary>
[TestClass]
public class MatchupTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "players_points": { "TestPlayer1": 12.5, "TestPlayer2": 0, "TestPlayer3": null }
        }
        """;

    /// <summary>
    /// Checks that the points of each player are read, with zero and null kept apart.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillPlayersPoints_WhenAnswerIsGiven()
    {
        var matchup = JsonSerializer.Deserialize<SleeperModels.Matchup>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(matchup);
        Assert.HasCount(3, matchup.PlayersPoints);
        Assert.AreEqual(12.5, matchup.PlayersPoints["TestPlayer1"]);
        Assert.AreEqual(0, matchup.PlayersPoints["TestPlayer2"]);
        Assert.IsNull(matchup.PlayersPoints["TestPlayer3"]);
    }
}
