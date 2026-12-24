using Bunit;
using FantasyInformator.App.Circuits;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.Settings;
using FantasyInformator.Logic.Services.Startup;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="MainLayout"/>.
/// </summary>
[TestClass]
public class MainLayoutTests
{
    private const string PageText = "TestPage";

    private BunitContext _context = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store and a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _context = new BunitContext();
        _ = _context.Services.AddSingleton<LimitedCallerNames>();
        _ = _context.Services.AddSingleton<CircuitIdHandler>();
        _ = _context.Services.AddSingleton(Options.Create(new AppSettings()));
        _ = _context.Services.AddSingleton(Substitute.For<INoticeBoard>());
        _store = _context.AddStore(_sender);
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the action that starts the application is sent once.
    /// </summary>
    [TestMethod]
    public async Task OnInitializedAsync_ShouldSendStartUpAction_WhenRenderedAsync()
    {
        _ = RenderMainLayout();

        await _sender.Received(1).Send(Arg.Any<DatabaseState.StartUpAction>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the page shows.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowBody_WhenDatabaseIsAwakeAsync()
    {
        await WakeUpDatabaseAsync();

        var component = RenderMainLayout();

        Assert.AreEqual(PageText, component.Find("main").TextContent.Trim());
    }

    /// <summary>
    /// Checks that the page does not show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldHideBody_WhenDatabaseIsNotAwake()
    {
        var component = RenderMainLayout();

        Assert.IsEmpty(component.FindAll("main"));
    }

    /// <summary>
    /// Checks that the error page shows the breaking notice instead of the page.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowBreakingNotice_WhenApplicationIsBrokenAsync()
    {
        await WakeUpDatabaseAsync();
        var notice = new Notice(NoticeLevel.Critical, "TestHeader", "TestMessage", ShowToUser: true, Exception: null);
        await new ApplicationState.MarkApplicationBrokenHandler(_store).Handle(
            new ApplicationState.MarkApplicationBrokenAction(notice),
            TestContext.CancellationToken);

        var component = RenderMainLayout();

        Assert.AreEqual("TestHeader", component.Find("h1").TextContent);
        Assert.IsEmpty(component.FindAll("main"));
    }

    /// <summary>
    /// Renders the layout with a made-up page.
    /// </summary>
    private IRenderedComponent<MainLayout> RenderMainLayout() =>
        _context.Render<MainLayout>(x => x.Add(y => y.Body, PageText));

    /// <summary>
    /// Puts in the state that the database is awake.
    /// </summary>
    private async Task WakeUpDatabaseAsync()
    {
        var startupLogic = Substitute.For<IStartupLogic>();
        _ = startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(true);

        await new DatabaseState.StartUpHandler(_store, _sender, startupLogic).Handle(
            new DatabaseState.StartUpAction(),
            TestContext.CancellationToken);
    }
}
