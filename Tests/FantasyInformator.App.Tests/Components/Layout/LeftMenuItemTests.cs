using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.Components.Styling;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="LeftMenuItem"/>.
/// </summary>
[TestClass]
public class LeftMenuItemTests
{
    private const string ItemText = "TestText";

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
    /// Checks that the item is a link to its page.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowLink_WhenHrefIsGiven()
    {
        var component = _context.Render<LeftMenuItem>(x => x
            .Add(y => y.Text, ItemText)
            .Add(y => y.Href, "test-page"));

        var link = component.Find("a");
        Assert.AreEqual(ItemText, link.TextContent.Trim());
        Assert.AreEqual("test-page", link.GetAttribute("href"));
        Assert.IsEmpty(component.FindAll("details"));
    }

    /// <summary>
    /// Checks that the item holds its submenu items.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowSubmenuItems_WhenHrefIsNotGiven()
    {
        var component = _context.Render<LeftMenuItem>(x => x
            .Add(y => y.Text, ItemText)
            .Add(y => y.SubmenuItems, "<li>TestItem</li>"));

        Assert.AreEqual(ItemText, component.Find("summary").TextContent.Trim());
        Assert.AreEqual("TestItem", component.Find("details li").TextContent);
        Assert.IsEmpty(component.FindAll("a"));
    }

    /// <summary>
    /// Checks that the message shows instead of the submenu items.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowSubmenuMessage_WhenSubmenuMessageIsGiven()
    {
        var component = _context.Render<LeftMenuItem>(x => x
            .Add(y => y.Text, ItemText)
            .Add(y => y.SubmenuMessage, "TestMessage")
            .Add(y => y.SubmenuItems, "<li>TestItem</li>"));

        Assert.AreEqual("TestMessage", component.Find("details p").TextContent);
        Assert.IsEmpty(component.FindAll("li"));
    }

    /// <summary>
    /// Checks that the item has the class of its color.
    /// </summary>
    [TestMethod]
    public void Render_ShouldUseColorClass_WhenColorIsGiven()
    {
        var component = _context.Render<LeftMenuItem>(x => x
            .Add(y => y.Text, ItemText)
            .Add(y => y.Color, new MenuColor("test-color")));

        Assert.Contains("test-color", component.Find("summary").ClassName!);
    }
}
