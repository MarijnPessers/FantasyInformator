using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of the state, which holds the current season and week.
/// </summary>
[TestClass]
public class StateTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "season": "2025",
          "week": 7
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var state = JsonSerializer.Deserialize<SleeperModels.State>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(state);
        Assert.AreEqual("2025", state.Season);
        Assert.AreEqual(7, state.Week);
    }
}
