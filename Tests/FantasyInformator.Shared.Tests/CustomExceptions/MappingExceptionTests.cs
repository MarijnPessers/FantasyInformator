using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Tests.CustomExceptions;

/// <summary>
/// Tests <see cref="MappingException"/>.
/// </summary>
[TestClass]
public sealed class MappingExceptionTests
{
    private const string Message = "TestMessage";
    private const string PropertyName = "TestPropertyName";

    /// <summary>
    /// Checks that the exception has no classes and no property when it's made without anything.
    /// </summary>
    [TestMethod]
    public void Constructor_ShouldLeaveClassesAndPropertyNull_WhenNothingIsGiven()
    {
        var exception = new MappingException();

        Assert.IsNull(exception.SourceType);
        Assert.IsNull(exception.TargetType);
        Assert.IsNull(exception.PropertyName);
    }

    /// <summary>
    /// Checks that the exception holds its message and its cause.
    /// </summary>
    [TestMethod]
    public void Constructor_ShouldHoldMessageAndCause_WhenBothAreGiven()
    {
        var cause = new InvalidOperationException("TestCause");

        var exception = new MappingException(Message, cause);

        Assert.AreEqual(Message, exception.Message);
        Assert.AreSame(cause, exception.InnerException);
    }

    /// <summary>
    /// Checks that the exception holds its message, both classes and the property, without a cause.
    /// </summary>
    [TestMethod]
    public void Constructor_ShouldHoldClassesAndProperty_WhenTheyAreGiven()
    {
        var exception = new MappingException(Message, typeof(string), typeof(Uri), PropertyName);

        Assert.AreEqual(Message, exception.Message);
        Assert.AreEqual(typeof(string), exception.SourceType);
        Assert.AreEqual(typeof(Uri), exception.TargetType);
        Assert.AreEqual(PropertyName, exception.PropertyName);
        Assert.IsNull(exception.InnerException);
    }
}
