using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Tests.CustomExceptions;

/// <summary>
/// Tests <see cref="LimitedCallException"/>.
/// </summary>
[TestClass]
public class LimitedCallExceptionTests
{
    /// <summary>
    /// Checks that every public constructor takes a call name, so no exception is made without one.
    /// </summary>
    [TestMethod]
    public void Constructors_ShouldTakeCallName_WhenTheyArePublic()
    {
        var constructorsWithoutCallName = typeof(LimitedCallException)
            .GetConstructors()
            .Where(constructor => !Array.Exists(constructor.GetParameters(), parameter => parameter.Name == "callName"))
            .ToList();

        Assert.IsEmpty(constructorsWithoutCallName);
    }
}
