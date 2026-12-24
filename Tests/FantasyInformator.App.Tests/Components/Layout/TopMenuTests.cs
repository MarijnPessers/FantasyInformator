using Bunit;
using FantasyInformator.App.Components.Layout;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="TopMenu"/>.
/// </summary>
[TestClass]
public class TopMenuTests
{
    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _context = new BunitContext();
        _ = _context.AddStore(Substitute.For<ISender<ClientPipeline>>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the logo links to the home page.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowLinkToHomePage_WhenRendered()
    {
        var component = _context.Render<TopMenu>();

        Assert.HasCount(1, component.FindAll("a[href='/'] > svg"));
    }
}
