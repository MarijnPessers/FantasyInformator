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

namespace FantasyInformator.State.Tests.Store.Databases;

/// <summary>
/// Tests <see cref="DatabaseWakeUpHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class DatabaseWakeUpHandlerTests
{
    private IDatabaseWakeUpLogic _databaseWakeUpLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in wake-up logic.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWakeUpLogic = Substitute.For<IDatabaseWakeUpLogic>();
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
    /// Checks that the wake-up status is <see cref="DatabaseWakeUpStatus.NotStarted"/> before any action is sent.
    /// </summary>
    [TestMethod]
    public void DatabaseWakeUpStatus_ShouldBeNotStarted_WhenNothingIsSentYet() =>
        Assert.AreEqual(DatabaseWakeUpStatus.NotStarted, _store.GetState<DatabaseState>().DatabaseWakeUpStatus);

    /// <summary>
    /// Checks that the wake-up status becomes <see cref="DatabaseWakeUpStatus.Awake"/> when the database answers.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSetAwake_WhenTheDatabaseAnswersAsync()
    {
        _ = _databaseWakeUpLogic.WakeUpAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new DatabaseWakeUpAction(), TestContext.CancellationToken);

        Assert.AreEqual(DatabaseWakeUpStatus.Awake, _store.GetState<DatabaseState>().DatabaseWakeUpStatus);
    }

    /// <summary>
    /// Checks that the wake-up status becomes <see cref="DatabaseWakeUpStatus.Unavailable"/> when the database does
    /// not answer.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSetUnavailable_WhenTheDatabaseDoesNotAnswerAsync()
    {
        _ = _databaseWakeUpLogic.WakeUpAsync(Arg.Any<CancellationToken>()).Returns(false);

        await _sender.Send(new DatabaseWakeUpAction(), TestContext.CancellationToken);

        Assert.AreEqual(DatabaseWakeUpStatus.Unavailable, _store.GetState<DatabaseState>().DatabaseWakeUpStatus);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(DatabaseState).Assembly];

            // Skips the state copy before each action, as in the application.
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_databaseWakeUpLogic);

        return services.BuildServiceProvider();
    }
}
