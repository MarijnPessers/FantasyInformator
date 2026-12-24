using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.ApplicationState;

namespace FantasyInformator.State.Tests.Store.Applications;

/// <summary>
/// Tests <see cref="UpdateLimitedCallsWithUnsavedDataHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class UpdateLimitedCallsWithUnsavedDataHandlerTests
{
    private const string FirstCallerName = "TestFirstCallerName";
    private const string SecondCallerName = "TestSecondCallerName";

    private static readonly DateTime FirstTime = new(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);
    private static readonly DateTime SecondTime = new(2020, 6, 7, 8, 9, 10, DateTimeKind.Utc);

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
    /// Checks that a limited call that is added twice is in the state once, with the new time.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldReplaceTheTime_WhenTheCallerNameIsAddedTwiceAsync()
    {
        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(FirstCallerName, FirstTime, IsSaved: false),
            TestContext.CancellationToken);

        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(FirstCallerName, SecondTime, IsSaved: false),
            TestContext.CancellationToken);

        var limitedCallsWithUnsavedData = _store.GetState<ApplicationState>().LimitedCallsWithUnsavedData;
        Assert.HasCount(1, limitedCallsWithUnsavedData);
        Assert.AreEqual(SecondTime, limitedCallsWithUnsavedData[0].ReceivedAtUtc);
    }

    /// <summary>
    /// Checks that only the limited call whose data is saved is removed.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldRemoveOnlyTheSavedLimitedCall_WhenItsDataIsSavedAsync()
    {
        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(FirstCallerName, FirstTime, IsSaved: false),
            TestContext.CancellationToken);
        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(SecondCallerName, SecondTime, IsSaved: false),
            TestContext.CancellationToken);

        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(FirstCallerName, ReceivedAtUtc: null, IsSaved: true),
            TestContext.CancellationToken);

        var limitedCallsWithUnsavedData = _store.GetState<ApplicationState>().LimitedCallsWithUnsavedData;
        Assert.HasCount(1, limitedCallsWithUnsavedData);
        Assert.AreEqual(SecondCallerName, limitedCallsWithUnsavedData[0].CallerName);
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
