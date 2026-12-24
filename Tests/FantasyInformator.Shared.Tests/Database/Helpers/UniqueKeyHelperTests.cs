using FantasyInformator.Shared.Database.Helpers;

namespace FantasyInformator.Shared.Tests.Database.Helpers;

/// <summary>
/// Tests <see cref="UniqueKeyHelper"/>.
/// </summary>
[TestClass]
public sealed class UniqueKeyHelperTests
{
    /// <summary>
    /// Checks that equal fields give equal texts.
    /// </summary>
    [TestMethod]
    public void ConcatenateFields_ShouldReturnTheSameText_WhenTheFieldsAreEqual()
    {
        var firstText = UniqueKeyHelper.ConcatenateFields(["TestCode", 1, null]);

        var secondText = UniqueKeyHelper.ConcatenateFields(["TestCode", 1, null]);

        Assert.AreEqual(firstText, secondText);
    }

    /// <summary>
    /// Checks that fields that only join into the same letters give different texts.
    /// </summary>
    [TestMethod]
    public void ConcatenateFields_ShouldReturnDifferentTexts_WhenTheSameLettersAreSplitDifferently()
    {
        var firstText = UniqueKeyHelper.ConcatenateFields(["Test", "Code"]);

        var secondText = UniqueKeyHelper.ConcatenateFields(["TestC", "ode"]);

        Assert.AreNotEqual(firstText, secondText);
    }
}
