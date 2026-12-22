using FantasyInformator.Logic.Services.Databases;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Enums;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.DatabaseState;

namespace FantasyInformator.State.Tests.Store;

/// <summary>
/// Tests <see cref="DatabaseState"/>.
/// </summary>
[TestClass]
public class DatabaseStateTests
{
    private IDatabaseWakeUpLogic _databaseWakeUpLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in wake-up logic that says the database is awake.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWakeUpLogic = Substitute.For<IDatabaseWakeUpLogic>();
        _ = _databaseWakeUpLogic.WakeUpAsync(Arg.Any<CancellationToken>()).Returns(true);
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
    /// Checks that the wake-up status is <see cref="DatabaseWakeUpStatus.NotStarted"/> after it was changed and the
    /// state was initialized.
    /// </summary>
    [TestMethod]
    public async Task Initialize_ShouldResetTheState_WhenTheStateWasChangedAsync()
    {
        await _sender.Send(new DatabaseWakeUpAction(), TestContext.CancellationToken);
        var databaseState = _store.GetState<DatabaseState>();

        databaseState.Initialize();

        Assert.AreEqual(DatabaseWakeUpStatus.NotStarted, databaseState.DatabaseWakeUpStatus);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(DatabaseState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_databaseWakeUpLogic);

        return services.BuildServiceProvider();
    }
}
