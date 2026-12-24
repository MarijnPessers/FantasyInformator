using Bunit;
using FantasyInformator.App.Components.Controls;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="ImportTables"/>.
/// </summary>
[TestClass]
public class ImportTablesTests
{
    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _context = new BunitContext();

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that each table name shows, in the given order.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowEachTable_WhenTablesAreGiven()
    {
        List<string> tables = ["TestTable3", "TestTable1", "TestTable2"];

        var component = _context.Render<ImportTables>(x => x.Add(y => y.Tables, tables));

        Assert.AreSequenceEqual(tables, [.. component.FindAll("li").Select(x => x.TextContent)]);
    }
}
