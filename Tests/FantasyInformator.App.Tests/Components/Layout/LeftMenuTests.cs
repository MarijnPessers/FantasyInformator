using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.ExternalData;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="LeftMenu"/>.
/// </summary>
[TestClass]
public class LeftMenuTests
{
    private const string UnknownCallerName = "TestCallerName";
    private const string UnsavedDataLink = "a[href^='unsaved-data/']";

    private BunitContext _context = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _context = new BunitContext();
        _ = _context.Services.AddSingleton<LimitedCallerNames>();
        _store = _context.AddStore(Substitute.For<ISender<ClientPipeline>>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that each import call has a link to its page.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowEachImportCall_WhenRendered()
    {
        var component = RenderLeftMenu();

        Assert.AreSequenceEqual(
            ImportCalls.All.Select(x => x.Href).ToList(),
            [.. component.FindAll("a").Select(x => x.GetAttribute("href"))]);
    }

    /// <summary>
    /// Checks that a message shows instead of links to unsaved data.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowMessage_WhenThereIsNoUnsavedData()
    {
        var component = RenderLeftMenu();

        Assert.AreEqual(Texts.NoUnsavedDataMessage, component.Find("details p").TextContent);
        Assert.IsEmpty(component.FindAll(UnsavedDataLink));
    }

    /// <summary>
    /// Checks that the link to the unsaved data shows the data name of the limited call.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowDataName_WhenLimitedCallIsKnownAsync()
    {
        await AddUnsavedDataAsync(TestLimitedCallService.CallerName);

        var component = RenderLeftMenu();

        Assert.AreEqual(TestLimitedCallService.DataName, component.Find(UnsavedDataLink).TextContent.Trim());
    }

    /// <summary>
    /// Checks that the link to the unsaved data shows the caller name.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowCallerName_WhenLimitedCallIsUnknownAsync()
    {
        await AddUnsavedDataAsync(UnknownCallerName);

        var component = RenderLeftMenu();

        Assert.AreEqual(UnknownCallerName, component.Find(UnsavedDataLink).TextContent.Trim());
    }

    /// <summary>
    /// Renders the menu while a made-up page is open.
    /// </summary>
    private IRenderedComponent<LeftMenu> RenderLeftMenu() =>
        _context.Render<LeftMenu>(x => x.Add(y => y.CurrentUri, new Uri("http://localhost/test-page")));

    /// <summary>
    /// Puts a limited call with unsaved data in the state.
    /// </summary>
    private async Task AddUnsavedDataAsync(string callerName) =>
        await new ApplicationState.UpdateLimitedCallsWithUnsavedDataHandler(_store).Handle(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(
                callerName,
                ReceivedAtUtc: null,
                IsSaved: false),
            TestContext.CancellationToken);
}
