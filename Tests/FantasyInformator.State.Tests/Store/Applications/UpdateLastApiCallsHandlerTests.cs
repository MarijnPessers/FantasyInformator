using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.ApplicationState;

namespace FantasyInformator.State.Tests.Store.Applications;

/// <summary>
/// Tests <see cref="UpdateLastApiCallsHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class UpdateLastApiCallsHandlerTests
{
    private const string FirstCallerName = "TestFirstCallerName";
    private const string SecondCallerName = "TestSecondCallerName";

    private static readonly DateTime FirstTime = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
    private static readonly DateTime SecondTime = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);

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
    /// Checks that a second action replaces the last API calls of the first one.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldReplaceTheLastApiCalls_WhenSentTwiceAsync()
    {
        await _sender.Send(
            new UpdateLastApiCallsAction(new Dictionary<string, DateTime>
            {
                [FirstCallerName] = FirstTime,
                [SecondCallerName] = SecondTime,
            }),
            TestContext.CancellationToken);

        await _sender.Send(
            new UpdateLastApiCallsAction(new Dictionary<string, DateTime> { [SecondCallerName] = FirstTime }),
            TestContext.CancellationToken);

        var lastApiCalls = _store.GetState<ApplicationState>().LastApiCalls;
        Assert.HasCount(1, lastApiCalls);
        Assert.AreEqual(SecondCallerName, lastApiCalls[0].CallerName);
        Assert.AreEqual(FirstTime, lastApiCalls[0].CalledAtUtc);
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
