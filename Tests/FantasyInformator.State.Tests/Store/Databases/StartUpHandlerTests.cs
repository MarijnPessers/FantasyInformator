using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.Logic.Services.Startup;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Enums;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.DatabaseState;

namespace FantasyInformator.State.Tests.Store.Databases;

/// <summary>
/// Tests <see cref="StartUpHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class StartUpHandlerTests
{
    private IStartupLogic _startupLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in startup logic.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _startupLogic = Substitute.For<IStartupLogic>();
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
        _ = _startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new StartUpAction(), TestContext.CancellationToken);

        Assert.AreEqual(DatabaseWakeUpStatus.Awake, _store.GetState<DatabaseState>().DatabaseWakeUpStatus);
    }

    /// <summary>
    /// Checks that the wake-up status becomes <see cref="DatabaseWakeUpStatus.Unavailable"/> when the database does
    /// not answer.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSetUnavailable_WhenTheDatabaseDoesNotAnswerAsync()
    {
        _ = _startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(false);

        await _sender.Send(new StartUpAction(), TestContext.CancellationToken);

        Assert.AreEqual(DatabaseWakeUpStatus.Unavailable, _store.GetState<DatabaseState>().DatabaseWakeUpStatus);
    }

    /// <summary>
    /// Checks that the last-call times are loaded only when the database answers.
    /// </summary>
    [TestMethod]
    [DataRow(true, 1)]
    [DataRow(false, 0)]
    public async Task Handle_ShouldLoadLastCallTimes_WhenTheDatabaseAnswersAsync(bool isAwake, int loadCount)
    {
        _ = _startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(isAwake);

        await _sender.Send(new StartUpAction(), TestContext.CancellationToken);

        _ = await _startupLogic.Received(loadCount).LoadLastCallTimesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that unsaved data is checked for when the database answers.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldCheckForUnsavedData_WhenTheDatabaseAnswersAsync()
    {
        _ = _startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new StartUpAction(), TestContext.CancellationToken);

        await _startupLogic.Received(1).CheckForUnsavedLimitedCallDataAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that unsaved data isn't checked for when the database doesn't answer.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldNotCheckForUnsavedData_WhenTheDatabaseDoesNotAnswerAsync()
    {
        _ = _startupLogic.WakeUpDatabaseAsync(Arg.Any<CancellationToken>()).Returns(false);

        await _sender.Send(new StartUpAction(), TestContext.CancellationToken);

        await _startupLogic.DidNotReceive().CheckForUnsavedLimitedCallDataAsync(Arg.Any<CancellationToken>());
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
        _ = services.AddSingleton(_startupLogic);
        _ = services.AddSingleton(Substitute.For<ISeasonLogic>());

        return services.BuildServiceProvider();
    }
}
