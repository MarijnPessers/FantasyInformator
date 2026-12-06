using System.Reflection;
using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Tests.CustomExceptions;

/// <summary>
/// Tests <see cref="LimitedCallException"/>.
/// </summary>
[TestClass]
public class LimitedCallExceptionTests
{
    /// <summary>
    /// Checks that each public constructor without a call name is marked obsolete as an error, so calling it gives a
    /// build error.
    /// </summary>
    [TestMethod]
    public void Constructors_ShouldGiveBuildError_WhenTheyTakeNoCallName()
    {
        var constructorsWithoutBuildError = typeof(LimitedCallException)
            .GetConstructors()
            .Where(constructor => !constructor.GetParameters().Any(parameter => parameter.Name == "callName"))
            .Where(constructor => constructor.GetCustomAttribute<ObsoleteAttribute>() is not { IsError: true })
            .ToList();

        Assert.IsEmpty(constructorsWithoutBuildError);
    }
}
