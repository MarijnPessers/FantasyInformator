using FantasyInformator.App.ExternalData;

namespace FantasyInformator.App.Tests.ExternalData;

/// <summary>
/// Tests <see cref="ImportCalls"/>.
/// </summary>
[TestClass]
public class ImportCallsTests
{
    /// <summary>
    /// Checks that every dependency stands above the import call that needs it.
    /// </summary>
    [TestMethod]
    public void All_ShouldHoldEachDependencyAboveItsImportCall_WhenRead()
    {
        var callerNamesWithoutDependencyAbove = ImportCalls.All
            .Index()
            .Where(x => x.Item.Dependencies.Except(ImportCalls.All.Take(x.Index)).Any())
            .Select(x => x.Item.CallerName);

        Assert.IsEmpty(callerNamesWithoutDependencyAbove);
    }

    /// <summary>
    /// Checks that no two import calls have the same caller name.
    /// </summary>
    [TestMethod]
    public void All_ShouldHoldEachCallerNameOnce_WhenRead()
    {
        var callerNames = ImportCalls.All.Select(importCall => importCall.CallerName).ToList();

        CollectionAssert.AllItemsAreUnique(callerNames);
    }
}
