using FantasyInformator.App.Extensions;

namespace FantasyInformator.App.Tests.Extensions;

/// <summary>
/// Tests <see cref="TimeSpanExtensions"/>.
/// </summary>
[TestClass]
public class TimeSpanExtensionsTests
{
    /// <summary>
    /// Checks that only the largest unit is shown, rounded down, in singular or plural.
    /// </summary>
    [TestMethod]
    [DataRow(-5, "0 seconds")]
    [DataRow(1, "1 second")]
    [DataRow(59, "59 seconds")]
    [DataRow(60, "1 minute")]
    [DataRow(3_599, "59 minutes")]
    [DataRow(3_600, "1 hour")]
    [DataRow(86_399, "23 hours")]
    [DataRow(90_000, "1 day")]
    [DataRow(172_800, "2 days")]
    public void ToLargestUnitText_ShouldShowOnlyTheLargestUnit_WhenCalled(int seconds, string expectedText) =>
        Assert.AreEqual(expectedText, TimeSpan.FromSeconds(seconds).ToLargestUnitText());
}
