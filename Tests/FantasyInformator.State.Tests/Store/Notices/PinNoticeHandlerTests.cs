using FantasyInformator.Shared.Notices;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.NoticeState;

namespace FantasyInformator.State.Tests.Store.Notices;

/// <summary>
/// Tests <see cref="PinNoticeHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class PinNoticeHandlerTests
{
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _serviceProvider = CreateServices();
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

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(NoticeState).Assembly];
            x.UseStateTransactionBehavior = false;
        });

        return services.BuildServiceProvider();
    }
}
