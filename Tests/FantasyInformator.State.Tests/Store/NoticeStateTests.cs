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

namespace FantasyInformator.State.Tests.Store;

/// <summary>
/// Tests <see cref="NoticeState"/>.
/// </summary>
[TestClass]
public class NoticeStateTests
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
    /// Checks that the state has no notices after a notice was pinned and the state was initialized.
    /// </summary>
    [TestMethod]
    public async Task Initialize_ShouldResetTheState_WhenANoticeWasPinnedAsync()
    {
        var notice = new Notice(NoticeLevel.Information, "Players", "Players loaded.", false, null);
        await _sender.Send(new PinNoticeAction(notice), TestContext.CancellationToken);
        var noticeState = _store.GetState<NoticeState>();

        noticeState.Initialize();

        Assert.IsEmpty(noticeState.Notices);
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
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton<ILogger<PinNoticeHandler>>(new FakeLogger<PinNoticeHandler>());
        _ = services.AddSingleton(Options.Create(new StateLoggingSettings()));

        return services.BuildServiceProvider();
    }
}
