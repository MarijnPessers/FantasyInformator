using FantasyInformator.Domain.Administration;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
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
    private const string LeagueInstanceExternalId = "TestLeagueInstance";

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
    /// Checks that a second action with the same caller name and league instance replaces only that last API call.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldReplaceOnlyTheSameLastApiCall_WhenSentAgainAsync()
    {
        await _sender.Send(
            new UpdateLastApiCallsAction(CreateLastApiCall(FirstCallerName, string.Empty, FirstTime)),
            TestContext.CancellationToken);
        await _sender.Send(
            new UpdateLastApiCallsAction(CreateLastApiCall(FirstCallerName, LeagueInstanceExternalId, FirstTime)),
            TestContext.CancellationToken);
        await _sender.Send(
            new UpdateLastApiCallsAction(CreateLastApiCall(SecondCallerName, string.Empty, FirstTime)),
            TestContext.CancellationToken);

        await _sender.Send(
            new UpdateLastApiCallsAction(CreateLastApiCall(FirstCallerName, LeagueInstanceExternalId, SecondTime)),
            TestContext.CancellationToken);

        var lastApiCalls = _store.GetState<ApplicationState>().LastApiCalls;
        Assert.HasCount(3, lastApiCalls);
        Assert.AreEqual(
            LeagueInstanceExternalId,
            lastApiCalls.Single(lastApiCall => lastApiCall.CalledAtUtc == SecondTime).LeagueInstanceExternalId);
    }

    /// <summary>
    /// Creates a last API call with the given values.
    /// </summary>
    private static LastApiCall CreateLastApiCall(
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc) =>
        new()
        {
            CallerName = callerName,
            LeagueInstanceExternalId = leagueInstanceExternalId,
            CalledAtUtc = calledAtUtc,
        };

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
