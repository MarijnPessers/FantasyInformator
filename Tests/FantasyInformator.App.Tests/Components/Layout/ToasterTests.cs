using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.Settings;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Settings;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="Toaster"/>.
/// </summary>
[TestClass]
public class ToasterTests
{
    private const string Header = "TestHeader";

    private AppSettings _settings = null!;
    private BunitContext _context = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store and toasts that stay for a day.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _settings = new AppSettings { DisplayLevel = NoticeLevel.Warning, ToastDuration = TimeSpan.FromDays(1) };
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _context = new BunitContext();
        _ = _context.Services.AddSingleton(Options.Create(_settings));
        _store = _context.AddStore(_sender);
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that a notice at the display level shows as a toast.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowToast_WhenSeverityIsAtDisplayLevelAsync()
    {
        var component = _context.Render<Toaster>();

        await PinNoticeAsync(NoticeLevel.Warning, Header, showToUser: false);

        Assert.AreSequenceEqual([Header], FindToastHeaders(component));
    }

    /// <summary>
    /// Checks that a notice below the display level does not show.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldHideNotice_WhenSeverityIsBelowDisplayLevelAsync()
    {
        var component = _context.Render<Toaster>();

        await PinNoticeAsync(NoticeLevel.Success, Header, showToUser: false);

        Assert.IsEmpty(FindToastHeaders(component));
    }

    /// <summary>
    /// Checks that a notice below the display level shows when it is marked to show to the user.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowToast_WhenNoticeIsMarkedToShowToUserAsync()
    {
        var component = _context.Render<Toaster>();

        await PinNoticeAsync(NoticeLevel.Success, Header, showToUser: true);

        Assert.AreSequenceEqual([Header], FindToastHeaders(component));
    }

    /// <summary>
    /// Checks that a click removes the toast and keeps the others.
    /// </summary>
    [TestMethod]
    public async Task RemoveToast_ShouldRemoveOnlyThatToast_WhenClickedAsync()
    {
        var component = _context.Render<Toaster>();
        await PinNoticeAsync(NoticeLevel.Warning, "TestHeader1", showToUser: true);
        await PinNoticeAsync(NoticeLevel.Warning, "TestHeader2", showToUser: true);
        await PinNoticeAsync(NoticeLevel.Warning, "TestHeader3", showToUser: true);

        await component.FindAll("div.cursor-pointer")[1].ClickAsync(new MouseEventArgs());

        Assert.AreSequenceEqual(["TestHeader1", "TestHeader3"], FindToastHeaders(component));
    }

    /// <summary>
    /// Checks that a toast disappears by itself.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldRemoveToast_WhenToastDurationHasPassedAsync()
    {
        _settings.ToastDuration = TimeSpan.FromSeconds(1);
        var component = _context.Render<Toaster>();

        await PinNoticeAsync(NoticeLevel.Warning, Header, showToUser: true);

        Assert.AreSequenceEqual([Header], FindToastHeaders(component));
        await component.WaitForAssertionAsync(
            () => Assert.IsEmpty(FindToastHeaders(component)),
            TimeSpan.FromSeconds(10));
    }

    /// <summary>
    /// Returns the headers of the toasts that show.
    /// </summary>
    private static List<string> FindToastHeaders(IRenderedComponent<Toaster> component) =>
        [.. component.FindAll("p.font-bold").Select(x => x.TextContent)];

    /// <summary>
    /// Puts a notice in the state and renders the components that show notices again.
    /// </summary>
    private async Task PinNoticeAsync(NoticeLevel severity, string header, bool showToUser)
    {
        var handler = new NoticeState.PinNoticeHandler(
            _store,
            _sender,
            NullLogger<NoticeState.PinNoticeHandler>.Instance,
            Options.Create(new StateLoggingSettings()));
        var notice = new Notice(severity, header, "TestMessage", showToUser, Exception: null);

        await handler.Handle(new NoticeState.PinNoticeAction(notice), TestContext.CancellationToken);
        _context.Services.GetRequiredService<Subscriptions>().ReRenderSubscribers<NoticeState>();
    }
}
