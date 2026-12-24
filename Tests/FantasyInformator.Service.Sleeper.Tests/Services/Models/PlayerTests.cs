using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a player.
/// </summary>
[TestClass]
public class PlayerTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "first_name": "TestFirstName",
          "last_name": "TestLastName",
          "position": "TestPosition1",
          "fantasy_positions": ["TestPosition1", "TestPosition2", "TestPosition3"],
          "team": "TestTeam",
          "injury_status": "TestInjuryStatus"
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var player = JsonSerializer.Deserialize<SleeperModels.Player>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(player);
        Assert.AreEqual("TestFirstName", player.FirstName);
        Assert.AreEqual("TestLastName", player.LastName);
        Assert.AreEqual("TestPosition1", player.Position);
        Assert.AreSequenceEqual(["TestPosition1", "TestPosition2", "TestPosition3"], player.FantasyPositions);
        Assert.AreEqual("TestTeam", player.Team);
        Assert.AreEqual("TestInjuryStatus", player.InjuryStatus);
    }
}
