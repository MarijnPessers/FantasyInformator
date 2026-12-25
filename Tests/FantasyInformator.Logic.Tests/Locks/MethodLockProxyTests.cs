using AutoFixture;
using FantasyInformator.Logic.Locks;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Locks;

/// <summary>
/// Tests the method lock proxy around a stand-in, one test at a time, because the tests share the locks.
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class MethodLockProxyTests(TestContext testContext)
{
    private static readonly TimeSpan MaximumWait = TimeSpan.FromSeconds(5);

    private int _firstNumber;
    private int _secondNumber;
    private TaskCompletionSource<int> _firstRun = null!;
    private INumberLogic _logic = null!;
    private INumberLogic _proxy = null!;

    /// <summary>
    /// Makes the proxy around a stand-in, and a first run that ends when the test says so.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _firstNumber = fixture.Create<int>();
        _secondNumber = fixture.Create<int>();
        _firstRun = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        _logic = Substitute.For<INumberLogic>();
        _proxy = CreateProxy(_logic);
    }

    /// <summary>
    /// Checks that the proxy returns the number when the method isn't running yet.
    /// </summary>
    [TestMethod]
    public async Task GetNumberAsync_ShouldReturnTheNumber_WhenTheMethodIsNotRunning()
    {
        _ = _logic.GetNumberAsync(testContext.CancellationToken).Returns(_firstNumber);

        var result = await _proxy.GetNumberAsync(testContext.CancellationToken)
            .WaitAsync(MaximumWait, testContext.CancellationToken);

        Assert.AreEqual(_firstNumber, result);
    }

    /// <summary>
    /// Checks that a second run waits until the first run of the same method ends.
    /// </summary>
    [TestMethod]
    public async Task GetNumberAsync_ShouldWait_WhenTheSameMethodIsRunning()
    {
        _ = _logic.GetNumberAsync(testContext.CancellationToken)
            .Returns(_firstRun.Task, Task.FromResult(_secondNumber));

        var first = _proxy.GetNumberAsync(testContext.CancellationToken);
        var second = _proxy.GetNumberAsync(testContext.CancellationToken);
        var secondEndedBeforeFirst = second.IsCompleted;
        await EndFirstRunAsync(first, second);

        Assert.IsFalse(secondEndedBeforeFirst);
        Assert.AreEqual(_firstNumber, await first);
        Assert.AreEqual(_secondNumber, await second);
    }

    /// <summary>
    /// Checks that a second run also waits when it goes through another proxy, as in another browser tab.
    /// </summary>
    [TestMethod]
    public async Task GetNumberAsync_ShouldWait_WhenTheSameMethodIsRunningThroughAnotherProxy()
    {
        var otherLogic = Substitute.For<INumberLogic>();
        var otherProxy = CreateProxy(otherLogic);
        _ = _logic.GetNumberAsync(testContext.CancellationToken).Returns(_firstRun.Task);
        _ = otherLogic.GetNumberAsync(testContext.CancellationToken).Returns(_secondNumber);

        var first = _proxy.GetNumberAsync(testContext.CancellationToken);
        var second = otherProxy.GetNumberAsync(testContext.CancellationToken);
        var secondEndedBeforeFirst = second.IsCompleted;
        await EndFirstRunAsync(first, second);

        Assert.IsFalse(secondEndedBeforeFirst);
        Assert.AreEqual(_secondNumber, await second);
    }

    /// <summary>
    /// Checks that the lock opens when the first run throws, so the second run still runs.
    /// </summary>
    [TestMethod]
    public async Task GetNumberAsync_ShouldReturnTheNumber_WhenTheFirstRunThrew()
    {
        _ = _logic.GetNumberAsync(testContext.CancellationToken)
            .Returns(Task.FromException<int>(new InvalidOperationException()), Task.FromResult(_secondNumber));

        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => _proxy.GetNumberAsync(testContext.CancellationToken));
        var result = await _proxy.GetNumberAsync(testContext.CancellationToken)
            .WaitAsync(MaximumWait, testContext.CancellationToken);

        Assert.AreEqual(_secondNumber, result);
    }

    /// <summary>
    /// Checks that a method doesn't wait for another method.
    /// </summary>
    [TestMethod]
    public async Task GetOtherNumberAsync_ShouldNotWait_WhenAnotherMethodIsRunning()
    {
        _ = _logic.GetNumberAsync(testContext.CancellationToken).Returns(_firstRun.Task);
        _ = _logic.GetOtherNumberAsync(testContext.CancellationToken).Returns(_secondNumber);

        var first = _proxy.GetNumberAsync(testContext.CancellationToken);
        var second = _proxy.GetOtherNumberAsync(testContext.CancellationToken);
        var secondEndedBeforeFirst = second.IsCompleted;
        await EndFirstRunAsync(first, second);

        Assert.IsTrue(secondEndedBeforeFirst);
    }

    /// <summary>
    /// Checks that a second run also waits when the method returns no data.
    /// </summary>
    [TestMethod]
    public async Task CheckNumbersAsync_ShouldWait_WhenTheSameMethodIsRunning()
    {
        _ = _logic.CheckNumbersAsync(testContext.CancellationToken).Returns(_firstRun.Task, Task.CompletedTask);

        var first = _proxy.CheckNumbersAsync(testContext.CancellationToken);
        var second = _proxy.CheckNumbersAsync(testContext.CancellationToken);
        var secondEndedBeforeFirst = second.IsCompleted;
        await EndFirstRunAsync(first, second);

        Assert.IsFalse(secondEndedBeforeFirst);
    }

    /// <summary>
    /// Makes a method lock proxy around the given stand-in.
    /// </summary>
    private static INumberLogic CreateProxy(INumberLogic logic) =>
        (INumberLogic)MethodLockProxy.CreateProxy(typeof(INumberLogic), logic);

    /// <summary>
    /// Ends the first run, and waits until both runs end.
    /// </summary>
    private Task EndFirstRunAsync(Task first, Task second)
    {
        _firstRun.SetResult(_firstNumber);

        return Task.WhenAll(first, second).WaitAsync(MaximumWait, testContext.CancellationToken);
    }

    /// <summary>
    /// The interface the proxy implements; public, so the proxy can implement it.
    /// </summary>
    public interface INumberLogic
    {
        /// <summary>
        /// Returns a number.
        /// </summary>
        Task<int> GetNumberAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Returns another number.
        /// </summary>
        Task<int> GetOtherNumberAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Checks the numbers, and returns no data.
        /// </summary>
        Task CheckNumbersAsync(CancellationToken cancellationToken);
    }
}
