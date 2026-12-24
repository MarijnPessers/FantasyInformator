namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests the class MapGeneratorException.
/// </summary>
[TestClass]
public class MapGeneratorExceptionTests
{
    /// <summary>
    /// Checks that an exception made without a message has no cause.
    /// </summary>
    [TestMethod]
    public void Constructor_ShouldLeaveCauseEmpty_WhenNothingIsGiven()
    {
        var result = new MapGeneratorException();

        Assert.IsNull(result.InnerException);
    }

    /// <summary>
    /// Checks that the message and the cause are kept.
    /// </summary>
    [TestMethod]
    public void Constructor_ShouldKeepMessageAndCause_WhenBothAreGiven()
    {
        var cause = new InvalidOperationException();

        var result = new MapGeneratorException("Test message", cause);

        Assert.AreEqual("Test message", result.Message);
        Assert.AreSame(cause, result.InnerException);
    }
}
