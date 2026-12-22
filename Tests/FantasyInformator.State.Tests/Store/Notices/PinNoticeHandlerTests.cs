using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Settings;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.NoticeState;

namespace FantasyInformator.State.Tests.Store.Notices;

/// <summary>
/// Tests <see cref="PinNoticeHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class PinNoticeHandlerTests
{
    private FakeLogger<PinNoticeHandler> _logger = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in logger and the stack trace logged from Warning up.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _logger = new FakeLogger<PinNoticeHandler>();
        _serviceProvider = CreateServices(_logger);
        _sender = _serviceProvider.GetRequiredService<ISender<ClientPipeline>>();
        _store = _serviceProvider.GetRequiredService<IStore>();
    }

    /// <summary>
    /// Disposes the services.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    /// <summary>
    /// Checks that a second pinned notice comes after the first one.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldAddTheNoticeAfterTheEarlierOnes_WhenNoticesWerePinnedBeforeAsync()
    {
        var firstNotice = new Notice(NoticeLevel.Information, "Players", "Players loaded.", false, null);
        var secondNotice = new Notice(NoticeLevel.Error, "Database", "Saving failed.", true, null);
        await _sender.Send(new PinNoticeAction(firstNotice), TestContext.CancellationToken);

        await _sender.Send(new PinNoticeAction(secondNotice), TestContext.CancellationToken);

        Assert.AreSequenceEqual([firstNotice, secondNotice], _store.GetState<NoticeState>().Notices);
    }

    /// <summary>
    /// Checks that a critical notice marks the application as broken by that notice.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldMarkTheApplicationAsBroken_WhenNoticeIsCriticalAsync()
    {
        var notice = new Notice(NoticeLevel.Critical, "Database", "A waiting file can't be saved.", true, null);

        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);

        var applicationState = _store.GetState<ApplicationState>();
        Assert.IsTrue(applicationState.IsBroken);
        Assert.AreEqual(notice, applicationState.BreakingNotice);
    }

    /// <summary>
    /// Checks that an error notice doesn't mark the application as broken.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldNotMarkTheApplicationAsBroken_WhenNoticeIsAnErrorAsync()
    {
        var notice = new Notice(NoticeLevel.Error, "Database", "Saving failed.", true, null);

        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);

        Assert.IsFalse(_store.GetState<ApplicationState>().IsBroken);
    }

    /// <summary>
    /// Checks that a notice is logged at its own level, with its header, message and exception.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldLogTheNoticeAtItsLevel_WhenPinnedAsync()
    {
        var exception = new InvalidOperationException("The database isn't available.");
        var notice = new Notice(NoticeLevel.Error, "Database", "Saving failed.", true, exception);

        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);

        var record = _logger.LatestRecord;
        Assert.AreEqual(LogLevel.Error, record.Level);
        Assert.Contains("Database: Saving failed.", record.Message);
        Assert.AreEqual(exception, record.Exception);
    }

    /// <summary>
    /// Checks that a warning is logged with the stack trace of the notice.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldLogTheStackTrace_WhenNoticeIsAtTheStackTraceLevelAsync()
    {
        var notice = new Notice(NoticeLevel.Warning, "Players", "Some players have no team.", false, null);

        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);

        Assert.Contains(notice.StackTrace, _logger.LatestRecord.Message);
    }

    /// <summary>
    /// Checks that an information notice is logged without the stack trace of the notice.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldNotLogTheStackTrace_WhenNoticeIsBelowTheStackTraceLevelAsync()
    {
        var notice = new Notice(NoticeLevel.Information, "Players", "Players loaded.", false, null);

        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);

        Assert.DoesNotContain(notice.StackTrace, _logger.LatestRecord.Message);
    }

    private static ServiceProvider CreateServices(FakeLogger<PinNoticeHandler> logger)
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(NoticeState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton<ILogger<PinNoticeHandler>>(logger);
        _ = services.AddSingleton(Options.Create(new StateLoggingSettings
        {
            IncludeStackTracingLevel = NoticeLevel.Warning,
        }));

        return services.BuildServiceProvider();
    }
}
