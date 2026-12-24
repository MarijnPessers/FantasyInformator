using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services.Models;

/// <summary>
/// Tests the field names of a user.
/// </summary>
[TestClass]
public class UserTests
{
    private const string AnswerText = /*lang=json,strict*/ """
        {
          "user_id": "TestUserId",
          "display_name": "TestDisplayName"
        }
        """;

    /// <summary>
    /// Checks that each field of the answer is read.
    /// </summary>
    [TestMethod]
    public void Deserialize_ShouldFillEachField_WhenAnswerIsGiven()
    {
        var user = JsonSerializer.Deserialize<SleeperModels.User>(AnswerText, SleeperJson.SerializerOptions);

        Assert.IsNotNull(user);
        Assert.AreEqual("TestUserId", user.UserId);
        Assert.AreEqual("TestDisplayName", user.DisplayName);
    }
}
