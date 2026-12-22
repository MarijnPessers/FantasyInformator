using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.SpinnerState;

namespace FantasyInformator.State.Tests.Store.Spinners;

/// <summary>
/// Tests <see cref="SpinnerStartHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class SpinnerStartHandlerTests
{
    private const string DatabaseMessage = "Connecting to database";
    private const string TestMessage = "This is a test";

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
    /// Checks that the spinner is shown when the first spinner starts.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldShowTheSpinner_WhenNoSpinnerWasActiveAsync()
    {
        await _sender.Send(new SpinnerStartAction(Guid.NewGuid(), DatabaseMessage), TestContext.CancellationToken);

        Assert.IsTrue(_store.GetState<SpinnerState>().IsSpinnerShown);
    }

    /// <summary>
    /// Checks that the message of the first spinner, "Connecting to database", stays shown when a second one starts.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldShowTheOldestMessage_WhenTwoSpinnersAreActiveAsync()
    {
        await _sender.Send(new SpinnerStartAction(Guid.NewGuid(), DatabaseMessage), TestContext.CancellationToken);

        await _sender.Send(new SpinnerStartAction(Guid.NewGuid(), TestMessage), TestContext.CancellationToken);

        Assert.AreEqual(DatabaseMessage, _store.GetState<SpinnerState>().ShownSpinner?.Message);
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(SpinnerState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();

        return services.BuildServiceProvider();
    }
}
