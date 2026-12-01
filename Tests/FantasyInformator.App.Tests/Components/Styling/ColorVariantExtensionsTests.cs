using FantasyInformator.App.Components.Styling;

namespace FantasyInformator.App.Tests.Components.Styling;

/// <summary>
/// Tests <see cref="ColorVariantExtensions"/>.
/// </summary>
[TestClass]
public class ColorVariantExtensionsTests
{
    /// <summary>
    /// Checks that a color variant gives its background class and a text class that reads well on it.
    /// </summary>
    [TestMethod]
    [DataRow(ColorVariant.Primary, "bg-primary text-white")]
    [DataRow(ColorVariant.Warning, "bg-warning text-dark")]
    [DataRow(ColorVariant.Dark, "bg-dark text-white")]
    public void ToColorClasses_ShouldGiveTheBackgroundAndAReadableTextColor_WhenCalled(
        ColorVariant colorVariant,
        string expectedColorClasses) =>
        Assert.AreEqual(expectedColorClasses, colorVariant.ToColorClasses());

    /// <summary>
    /// Checks that every color variant gives color classes.
    /// </summary>
    [TestMethod]
    public void ToColorClasses_ShouldGiveClasses_WhenCalledForAnyColorVariant()
    {
        var colorVariantsWithoutClasses = Enum.GetValues<ColorVariant>()
            .Where(colorVariant => string.IsNullOrEmpty(colorVariant.ToColorClasses()))
            .ToList();

        Assert.IsEmpty(colorVariantsWithoutClasses);
    }
}
