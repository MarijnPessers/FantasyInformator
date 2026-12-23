using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.LimitedCalls;
using FantasyInformator.State.Store;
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
    private const string FirstCallerName = "TestFirstCallerName";
    private const string SecondCallerName = "TestSecondCallerName";

    private static readonly DateTime FirstTime = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
    private static readonly DateTime SecondTime = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);

    private ISender<ClientPipeline> _sender = null!;
    private LimitedCallRegister _register = null!;

    /// <summary>
    /// Makes the register with a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _register = new LimitedCallRegister(_sender);
    }

    /// <summary>
    /// Checks that a caller name without a last-call time gives false.
    /// </summary>
    [TestMethod]
    public void TryGetLastCallTime_ShouldReturnFalse_WhenTheCallerNameIsNotSet()
    {
        var result = _register.TryGetLastCallTime(FirstCallerName, out _);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a caller name with a last-call time gives true and that time.
    /// </summary>
    [TestMethod]
    public void TryGetLastCallTime_ShouldReturnTheTime_WhenTheCallerNameIsSet()
    {
        _ = _register.SetLastCallTime(FirstCallerName, FirstTime);

        var result = _register.TryGetLastCallTime(FirstCallerName, out var lastCallUtc);

        Assert.IsTrue(result);
        Assert.AreEqual(FirstTime, lastCallUtc);
    }

    /// <summary>
    /// Checks that after two caller names are set, the last send holds the times of both.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTime_ShouldSendTheTimesOfAllCallerNames_WhenCalledAsync()
    {
        _ = _register.SetLastCallTime(FirstCallerName, FirstTime);
        _ = _register.SetLastCallTime(SecondCallerName, SecondTime);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLastApiCallsAction>(action =>
                action.LastCallTimes.Count == 2
                && action.LastCallTimes[FirstCallerName] == FirstTime
                && action.LastCallTimes[SecondCallerName] == SecondTime),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an empty caller name gives false and pins one Error notice.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTime_ShouldReturnFalseAndPinError_WhenTheCallerNameIsEmpty()
    {
        var result = _register.SetLastCallTime(string.Empty, FirstTime);

        Assert.IsFalse(result);
        await _sender.Received(1).Send(
            Arg.Is<NoticeState.PinNoticeAction>(action => action.Notice.Severity == NoticeLevel.Error),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that after two caller names are added, the last send holds both with their times.
    /// </summary>
    [TestMethod]
    public async Task AddLimitedCallWithUnsavedData_ShouldSendAllCallerNames_WhenCalledAsync()
    {
        _register.AddLimitedCallWithUnsavedData(FirstCallerName, FirstTime);
        _register.AddLimitedCallWithUnsavedData(SecondCallerName, SecondTime);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action =>
                action.ReceivedTimes.Count == 2
                && action.ReceivedTimes[FirstCallerName] == FirstTime
                && action.ReceivedTimes[SecondCallerName] == SecondTime),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that adding the same caller name twice sends it once in the list.
    /// </summary>
    [TestMethod]
    public async Task AddLimitedCallWithUnsavedData_ShouldSendTheCallerNameOnce_WhenAddedTwiceAsync()
    {
        _register.AddLimitedCallWithUnsavedData(FirstCallerName, FirstTime);
        _register.AddLimitedCallWithUnsavedData(FirstCallerName, SecondTime);

        await _sender.Received(2).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action => action.ReceivedTimes.Count == 1),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that after one of two caller names is removed, the last send holds only the other.
    /// </summary>
    [TestMethod]
    public async Task RemoveLimitedCallWithUnsavedData_ShouldSendTheOtherCallerName_WhenOneIsRemovedAsync()
    {
        _register.AddLimitedCallWithUnsavedData(FirstCallerName, FirstTime);
        _register.AddLimitedCallWithUnsavedData(SecondCallerName, SecondTime);

        _register.RemoveLimitedCallWithUnsavedData(FirstCallerName);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action =>
                action.ReceivedTimes.Count == 1
                && action.ReceivedTimes[SecondCallerName] == SecondTime),
            Arg.Any<CancellationToken>());
    }
}
