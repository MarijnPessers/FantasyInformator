using FantasyInformator.Shared.Attributes;

namespace FantasyInformator.Shared.Tests.Attributes;

/// <summary>
/// Tests <see cref="CompareOnImportAttribute"/>.
/// </summary>
[TestClass]
public sealed class CompareOnImportAttributeTests
{
    /// <summary>
    /// Checks that the attribute holds the value it's made with.
    /// </summary>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void CompareOnImport_ShouldReturnTheGivenValue_WhenTheAttributeIsMade(bool compareOnImport)
    {
        var attribute = new CompareOnImportAttribute(compareOnImport);

        Assert.AreEqual(compareOnImport, attribute.CompareOnImport);
    }
}
