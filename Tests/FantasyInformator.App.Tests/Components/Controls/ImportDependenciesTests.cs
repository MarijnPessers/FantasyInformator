using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.App.ExternalData;
using FantasyInformator.App.Resources;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="ImportDependencies"/>.
/// </summary>
[TestClass]
public class ImportDependenciesTests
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
    /// Checks that each dependency has a link with its data name and page.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowLinkPerDependency_WhenThereAreDependencies()
    {
        List<ImportCall> dependencies =
        [
            CreateImportCall("TestCallerName1", "TestDataName1"),
            CreateImportCall("TestCallerName2", "TestDataName2"),
            CreateImportCall("TestCallerName3", "TestDataName3"),
        ];

        var component = _context.Render<ImportDependencies>(x => x.Add(y => y.Dependencies, dependencies));

        var links = component.FindAll("a");
        Assert.AreSequenceEqual(
            dependencies.Select(x => x.DataName).ToList(),
            [.. links.Select(x => x.TextContent.Trim())]);
        Assert.AreSequenceEqual(
            dependencies.Select(x => x.Href).ToList(),
            [.. links.Select(x => x.GetAttribute("href"))]);
    }

    /// <summary>
    /// Checks that a text shows instead of links.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowText_WhenThereAreNoDependencies()
    {
        var component = _context.Render<ImportDependencies>(x => x.Add(y => y.Dependencies, []));

        Assert.AreEqual(Texts.ImportNoDependencies, component.Markup.Trim());
    }

    /// <summary>
    /// Makes an import call with a caller name and a data name.
    /// </summary>
    private static ImportCall CreateImportCall(string callerName, string dataName) =>
        new()
        {
            CallerName = callerName,
            DataName = dataName,
            Source = "TestSource",
            ApiCallExample = "TestApiCallExample",
            Tables = [],
        };
}
