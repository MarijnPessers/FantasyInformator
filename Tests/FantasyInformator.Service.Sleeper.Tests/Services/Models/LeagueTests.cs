using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a league and its settings.
/// </summary>
[TestClass]
public class LeagueTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "league_id": "TestLeagueId",
          "name": "TestName",
          "season": "2025",
          "previous_league_id": "TestPreviousLeagueId",
          "roster_positions": ["TestSlot1", "TestSlot2", "TestSlot3"],
          "settings": { "taxi_slots": 4, "reserve_slots": 2 }
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var league = JsonSerializer.Deserialize<SleeperModels.League>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(league);
        Assert.AreEqual("TestLeagueId", league.LeagueId);
        Assert.AreEqual("TestName", league.Name);
        Assert.AreEqual("2025", league.Season);
        Assert.AreEqual("TestPreviousLeagueId", league.PreviousLeagueId);
        Assert.AreSequenceEqual(["TestSlot1", "TestSlot2", "TestSlot3"], league.RosterPositions);
        Assert.AreEqual(4, league.Settings.TaxiSlots);
        Assert.AreEqual(2, league.Settings.ReserveSlots);
    }
}
