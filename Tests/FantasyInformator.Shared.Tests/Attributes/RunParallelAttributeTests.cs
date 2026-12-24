using FantasyInformator.Shared.Attributes;

namespace FantasyInformator.Shared.Tests.Attributes;

/// <summary>
/// Tests <see cref="RunParallelAttribute"/>.
/// </summary>
[TestClass]
public sealed class RunParallelAttributeTests
{
    /// <summary>
    /// Checks that the attribute holds the value it's made with.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void RunParallel_ShouldReturnTheGivenValue_WhenTheAttributeIsMade(bool runParallel)
    {
        var attribute = new RunParallelAttribute(runParallel);

        Assert.AreEqual(runParallel, attribute.RunParallel);
    }
}
