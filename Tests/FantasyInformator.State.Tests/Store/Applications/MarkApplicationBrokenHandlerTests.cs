using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.ApplicationState;

namespace FantasyInformator.State.Tests.Store.Applications;

/// <summary>
/// Tests <see cref="MarkApplicationBrokenHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class MarkApplicationBrokenHandlerTests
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
    /// Checks that the application is marked as broken and keeps the notice.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldMarkTheApplicationAsBrokenByTheNotice_WhenSentAsync()
    {
        var notice = new Notice(NoticeLevel.Critical, "Database", "A waiting file can't be saved.", true, null);

        await _sender.Send(new MarkApplicationBrokenAction(notice), TestContext.CancellationToken);

        var applicationState = _store.GetState<ApplicationState>();
        Assert.IsTrue(applicationState.IsBroken);
        Assert.AreEqual(notice, applicationState.BreakingNotice);
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(ApplicationState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();

        return services.BuildServiceProvider();
    }
}
