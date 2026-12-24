using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a league user and its metadata.
/// </summary>
[TestClass]
public class LeagueUserTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "user_id": "TestUserId",
          "display_name": "TestDisplayName",
          "metadata": { "team_name": "TestTeamName" }
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var leagueUser = JsonSerializer.Deserialize<SleeperModels.LeagueUser>(
            AnswerText,
            SleeperJson.SerializerOptions);

        Assert.IsNotNull(leagueUser);
        Assert.AreEqual("TestUserId", leagueUser.UserId);
        Assert.AreEqual("TestDisplayName", leagueUser.DisplayName);
        Assert.AreEqual("TestTeamName", leagueUser.Metadata.TeamName);
    }
}
