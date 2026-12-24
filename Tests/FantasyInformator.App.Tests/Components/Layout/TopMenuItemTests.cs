using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.Components.Styling;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="TopMenuItem"/>.
/// </summary>
[TestClass]
public class TopMenuItemTests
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
    /// Checks that the link has the given text, page and color class.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowLink_WhenRendered()
    {
        var component = _context.Render<TopMenuItem>(x => x
            .Add(y => y.Text, "TestText")
            .Add(y => y.Href, "test-page")
            .Add(y => y.Color, new MenuColor("test-color")));

        var link = component.Find("a");
        Assert.AreEqual("TestText", link.TextContent.Trim());
        Assert.AreEqual("test-page", link.GetAttribute("href"));
        Assert.Contains("test-color", link.ClassName!);
    }
}
