using System.Text.Json;
using AutoFixture;
using FantasyInformator.Service.Sleeper.Services;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Services;

/// <summary>
/// Tests the reading of JSON, with users.
/// </summary>
[TestClass]
public class SleeperJsonTests
{
    private const int UserCount = 3;
    private const string NullAnswer = "null";

    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _fixture = new Fixture();

    /// <summary>
    /// Checks that the three users in the answer are returned, in the same order.
    /// </summary>
    [TestMethod]
    public void ConvertToExternalModels_ShouldReturnEachUser_WhenAnswerHoldsUsers()
    {
        List<SleeperModels.User> users = [.. _fixture.CreateMany<SleeperModels.User>(UserCount)];
        var answerText = JsonSerializer.Serialize(users, SleeperJson.SerializerOptions);

        var result = SleeperJson.ConvertToExternalModels<SleeperModels.User>(answerText);

        Assert.AreSequenceEqual(
            users.Select(user => user.UserId).ToList(),
            [.. result.Select(user => user.UserId)]);
    }

    /// <summary>
    /// Checks that no users are returned when the answer holds null.
    /// </summary>
    [TestMethod]
    public void ConvertToExternalModels_ShouldReturnNoUsers_WhenAnswerHoldsNull()
    {
        var result = SleeperJson.ConvertToExternalModels<SleeperModels.User>(NullAnswer);

        Assert.IsEmpty(result);
    }

    /// <summary>
    /// Checks that a list with the one user in the answer is returned.
    /// </summary>
    [TestMethod]
    public void ConvertToExternalModel_ShouldReturnOneUser_WhenAnswerHoldsUser()
    {
        var user = _fixture.Create<SleeperModels.User>();
        var answerText = JsonSerializer.Serialize(user, SleeperJson.SerializerOptions);

        var result = SleeperJson.ConvertToExternalModel<SleeperModels.User>(answerText);

        Assert.AreEqual(user.UserId, Assert.ContainsSingle(result).UserId);
    }

    /// <summary>
    /// Checks that no user is returned when the answer holds null.
    /// </summary>
    [TestMethod]
    public void ConvertToExternalModel_ShouldReturnNoUser_WhenAnswerHoldsNull()
    {
        var result = SleeperJson.ConvertToExternalModel<SleeperModels.User>(NullAnswer);

        Assert.IsEmpty(result);
    }
}
