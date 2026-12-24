using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.App.Resources;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="ReloadLabel"/>.
/// </summary>
[TestClass]
public class ReloadLabelTests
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
    /// Checks that the label tells that the data can be reloaded.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowCanReload_WhenDataCanBeReloaded()
    {
        var component = _context.Render<ReloadLabel>(x => x.Add(y => y.CanReload, true));

        Assert.AreEqual(Texts.ReloadLabelCanReload, component.Find("span").TextContent);
    }

    /// <summary>
    /// Checks that the label tells that it is too soon.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowTooSoon_WhenDataCannotBeReloaded()
    {
        var component = _context.Render<ReloadLabel>(x => x.Add(y => y.CanReload, false));

        Assert.AreEqual(Texts.ReloadLabelTooSoon, component.Find("span").TextContent);
    }
}
