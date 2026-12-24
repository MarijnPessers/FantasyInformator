using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a roster.
/// </summary>
[TestClass]
public class RosterTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "roster_id": 5,
          "owner_id": "TestOwnerId",
          "players": ["TestPlayer1", "TestPlayer2", "TestPlayer3"],
          "starters": ["TestPlayer1"],
          "reserve": ["TestPlayer2"],
          "taxi": ["TestPlayer3"]
        }
        """;

    private const string AnswerTextWithNullLists = /*lang=json,strict*/ """
        {
          "players": null,
          "starters": null,
          "reserve": null,
          "taxi": null
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var roster = JsonSerializer.Deserialize<SleeperModels.Roster>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(roster);
        Assert.AreEqual(5, roster.RosterId);
        Assert.AreEqual("TestOwnerId", roster.OwnerId);
        Assert.AreSequenceEqual(["TestPlayer1", "TestPlayer2", "TestPlayer3"], roster.Players);
        Assert.AreSequenceEqual(["TestPlayer1"], roster.Starters);
        Assert.AreSequenceEqual(["TestPlayer2"], roster.Reserve);
        Assert.AreSequenceEqual(["TestPlayer3"], roster.Taxi);
    }

    /// <summary>
    /// Checks that each list is empty when the answer holds null for it.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldGiveEmptyLists_WhenListsAreNull()
    {
        var roster = JsonSerializer.Deserialize<SleeperModels.Roster>(
            AnswerTextWithNullLists,
            SleeperJson.SerializerOptions);

        Assert.IsNotNull(roster);
        Assert.IsEmpty(roster.Players);
        Assert.IsEmpty(roster.Starters);
        Assert.IsEmpty(roster.Reserve);
        Assert.IsEmpty(roster.Taxi);
    }
}
