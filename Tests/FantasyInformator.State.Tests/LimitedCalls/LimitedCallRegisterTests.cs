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
    private const string FirstCallName = "TestFirstCallName";
    private const string SecondCallName = "TestSecondCallName";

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
    /// Checks that a call name without a last-call time gives false.
    /// </summary>
    [TestMethod]
    public void TryGetLastCallTime_ShouldReturnFalse_WhenTheCallNameIsNotSet()
    {
        var result = _register.TryGetLastCallTime(FirstCallName, out _);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a call name with a last-call time gives true and that time.
    /// </summary>
    [TestMethod]
    public void TryGetLastCallTime_ShouldReturnTheTime_WhenTheCallNameIsSet()
    {
        _register.SetLastCallTime(FirstCallName, FirstTime);

        var result = _register.TryGetLastCallTime(FirstCallName, out var lastCallUtc);

        Assert.IsTrue(result);
        Assert.AreEqual(FirstTime, lastCallUtc);
    }

    /// <summary>
    /// Checks that after two call names are set, the last send holds the times of both.
    /// </summary>
    [TestMethod]
    public async Task SetLastCallTime_ShouldSendTheTimesOfAllCallNames_WhenCalledAsync()
    {
        _register.SetLastCallTime(FirstCallName, FirstTime);
        _register.SetLastCallTime(SecondCallName, SecondTime);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLastApiCallsAction>(action =>
                action.LastCallTimes.Count == 2
                && action.LastCallTimes[FirstCallName] == FirstTime
                && action.LastCallTimes[SecondCallName] == SecondTime),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that after two call names are added, the last send holds both.
    /// </summary>
    [TestMethod]
    public async Task AddLimitedCallWithUnsavedData_ShouldSendAllCallNames_WhenCalledAsync()
    {
        _register.AddLimitedCallWithUnsavedData(FirstCallName);
        _register.AddLimitedCallWithUnsavedData(SecondCallName);

        await _sender.Received(1).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action =>
                action.CallNames.Count == 2
                && action.CallNames.Contains(FirstCallName)
                && action.CallNames.Contains(SecondCallName)),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that adding the same call name twice sends it once in the list.
    /// </summary>
    [TestMethod]
    public async Task AddLimitedCallWithUnsavedData_ShouldSendTheCallNameOnce_WhenAddedTwiceAsync()
    {
        _register.AddLimitedCallWithUnsavedData(FirstCallName);
        _register.AddLimitedCallWithUnsavedData(FirstCallName);

        await _sender.Received(2).Send(
            Arg.Is<ApplicationState.UpdateLimitedCallsWithUnsavedDataAction>(action => action.CallNames.Count == 1),
            Arg.Any<CancellationToken>());
    }
}
