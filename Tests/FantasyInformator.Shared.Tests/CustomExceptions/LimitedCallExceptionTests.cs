using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Tests.CustomExceptions;

/// <summary>
/// Tests <see cref="LimitedCallException"/>.
/// </summary>
[TestClass]
public class LimitedCallExceptionTests
{
    /// <summary>
    /// Checks that every public constructor takes a caller name, so no exception is made without one.
    /// </summary>
    [TestMethod]
    public void Constructors_ShouldTakeCallerName_WhenTheyArePublic()
    {
        var constructorsWithoutCallerName = typeof(LimitedCallException)
            .GetConstructors()
            .Where(constructor => !Array.Exists(constructor.GetParameters(), parameter => parameter.Name == "callerName"))
            .ToList();

        Assert.IsEmpty(constructorsWithoutCallerName);
    }
}
