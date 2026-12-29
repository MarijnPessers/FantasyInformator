using FantasyInformator.Domain.Administration;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.LimitedCalls;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.LimitedCalls;

/// <summary>
/// Tests <see cref="LimitedCallRegister"/>.
/// </summary>
[TestClass]
public class LimitedCallRegisterTests
{
    private const string CallerName = "TestCallerName";
    private const string OtherCallerName = "OtherTestCallerName";
    private const string LeagueInstanceExternalId = "TestLeagueInstance";

    private static readonly DateTime TestTime = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private ILimitedCallRegister _register = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the register with a stand-in sender and a real store.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _serviceProvider = CreateServices();
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _register = new LimitedCallRegister(_sender, _serviceProvider.GetRequiredService<IStore>());
    }

    /// <summary>
    /// Disposes the services.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    /// <summary>
    /// Checks that a caller name without a last-call time in the state gives false.
    /// </summary>
    [TestMethod]
    public void TryGetLastCallTime_ShouldReturnFalse_WhenTheStateHasNoTime()
    {
        var result = _register.TryGetLastCallTime(CallerName, out _);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a caller name with a last-call time in the state gives true and that time.
    /// </summary>
    [TestMethod]
    public async Task TryGetLastCallTime_ShouldReturnTheTime_WhenTheStateHasItAsync()
    {
        await SetLastApiCallInStateAsync(string.Empty);

        var result = _register.TryGetLastCallTime(CallerName, out var lastCallUtc);

        Assert.IsTrue(result);
        Assert.AreEqual(TestTime, lastCallUtc);
    }

    /// <summary>
    /// Checks that a caller name with only a last-call time for a league instance gives false.
    /// </summary>
    [TestMethod]
    public async Task TryGetLastCallTime_ShouldReturnFalse_WhenTheTimeIsForALeagueInstanceAsync()
    {
        await SetLastApiCallInStateAsync(LeagueInstanceExternalId);

        var result = _register.TryGetLastCallTime(CallerName, out _);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a caller name gives false when the state has only the last-call time of another caller name.
    /// </summary>
    [TestMethod]
    public async Task TryGetLastCallTime_ShouldReturnFalse_WhenTheTimeIsForAnotherCallerNameAsync()
    {
        await SetLastApiCallInStateAsync(string.Empty);

        var result = _register.TryGetLastCallTime(OtherCallerName, out _);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a last-call time that is put in the state gives true.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTimeAsync_ShouldReturnTrue_WhenTheStateHoldsTheTimeAsync()
    {
        var register = new LimitedCallRegister(
            _serviceProvider.GetRequiredService<ISender<ClientPipeline>>(),
            _serviceProvider.GetRequiredService<IStore>());

        var result = await register.SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            TestTime,
            TestContext.CancellationToken);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Checks that a last-call time that the action didn't put in the state gives false.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTimeAsync_ShouldReturnFalse_WhenTheStateDoesNotHoldTheTimeAsync()
    {
        var result = await _register.SetLastCallTimeAsync(CallerName, TestTime, TestContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that the time is sent with an empty league instance when none is given.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTimeAsync_ShouldSendAnEmptyLeagueInstance_WhenNoneIsGivenAsync()
    {
        _ = await _register.SetLastCallTimeAsync(CallerName, TestTime, TestContext.CancellationToken);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLastApiCallsAction>(action =>
                action.LastApiCall.CallerName == CallerName
                && action.LastApiCall.LeagueInstanceExternalId == string.Empty
                && action.LastApiCall.CalledAtUtc == TestTime),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that a given league instance is sent with the time.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTimeAsync_ShouldSendTheLeagueInstance_WhenOneIsGivenAsync()
    {
        _ = await _register.SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            TestTime,
            TestContext.CancellationToken);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLastApiCallsAction>(action =>
                action.LastApiCall.LeagueInstanceExternalId == LeagueInstanceExternalId),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an empty caller name gives false and pins one Error notice.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTimeAsync_ShouldReturnFalseAndPinError_WhenTheCallerNameIsEmptyAsync()
    {
        var result = await _register.SetLastCallTimeAsync(string.Empty, TestTime, TestContext.CancellationToken);

        Assert.IsFalse(result);
        await _sender.Received(1).Send(
            Arg.Is<NoticeState.PinNoticeAction>(action => action.Notice.Severity == NoticeLevel.Error),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an added limited call is sent as not saved, with its time.
    /// </summary>
    [TestMethod]
    public async Task AddLimitedCallWithUnsavedData_ShouldSendTheLimitedCallAsNotSaved_WhenCalledAsync()
    {
        _register.AddLimitedCallWithUnsavedData(CallerName, TestTime);

        await _sender.Received(1).Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(CallerName, TestTime, IsSaved: false),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that a removed limited call is sent as saved.
    /// </summary>
    [TestMethod]
    public async Task RemoveLimitedCallWithUnsavedData_ShouldSendTheLimitedCallAsSaved_WhenCalledAsync()
    {
        _register.RemoveLimitedCallWithUnsavedData(CallerName);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action =>
                action.CallerName == CallerName && action.IsSaved),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Puts a last API call of the test caller name in the state.
    /// </summary>
    private async Task SetLastApiCallInStateAsync(string leagueInstanceExternalId) =>
        await _serviceProvider.GetRequiredService<ISender<ClientPipeline>>().Send(
            new ApplicationState.UpdateLastApiCallsAction(new LastApiCall
            {
                CallerName = CallerName,
                LeagueInstanceExternalId = leagueInstanceExternalId,
                CalledAtUtc = TestTime,
            }),
            TestContext.CancellationToken);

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
