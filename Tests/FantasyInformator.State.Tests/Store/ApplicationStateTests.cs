using FantasyInformator.Domain.Administration;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.ApplicationState;

namespace FantasyInformator.State.Tests.Store;

/// <summary>
/// Tests <see cref="ApplicationState"/>.
/// </summary>
[TestClass]
public class ApplicationStateTests
{
    private const string CallerName = "TestCallerName";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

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
    /// Checks that the state has no last API calls or limited calls with unsaved data and isn't broken after it was
    /// changed and initialized.
    /// </summary>
    [TestMethod]
    public async Task Initialize_ShouldResetTheState_WhenTheStateWasChangedAsync()
    {
        var notice = new Notice(NoticeLevel.Critical, "Database", "A waiting file can't be saved.", true, null);
        await _sender.Send(new MarkApplicationBrokenAction(notice), TestContext.CancellationToken);
        await _sender.Send(
            new UpdateLastApiCallsAction(new LastApiCall { CallerName = CallerName, CalledAtUtc = CalledAtUtc }),
            TestContext.CancellationToken);
        await _sender.Send(
            new UpdateLimitedCallsWithUnsavedDataAction(CallerName, CalledAtUtc, IsSaved: false),
            TestContext.CancellationToken);
        var applicationState = _store.GetState<ApplicationState>();

        applicationState.Initialize();

        Assert.IsFalse(applicationState.IsBroken);
        Assert.IsNull(applicationState.BreakingNotice);
        Assert.IsEmpty(applicationState.LastApiCalls);
        Assert.IsEmpty(applicationState.LimitedCallsWithUnsavedData);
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
