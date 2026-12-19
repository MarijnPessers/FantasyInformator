using FantasyInformator.Shared.Extensions;

namespace FantasyInformator.Shared.Tests.Extensions;

/// <summary>
/// Tests <see cref="TypeExtensions"/>.
/// </summary>
[TestClass]
public sealed class TypeExtensionsTests
{
    /// <summary>
    /// Checks that the caller name is the full name of the type, a dot and the method name.
    /// </summary>
    [TestMethod]
    public void CreateCallerName_ShouldReturnTypeAndMethodName_WhenCalled()
    {
        var callerName = typeof(TypeExtensionsTests).CreateCallerName("TestMethod");

        Assert.AreEqual($"{typeof(TypeExtensionsTests).FullName}.TestMethod", callerName);
    }
}
