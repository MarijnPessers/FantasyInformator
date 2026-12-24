using System.Reflection;
using FantasyInformator.State.Behaviors;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Behaviors;

/// <summary>
/// Tests <see cref="StateLockBehavior{TAction, TResponse}"/>.
/// </summary>
[TestClass]
public class StateLockBehaviorTests
{
    private SemaphoreSlim _semaphore = null!;
    private StateLocks _stateLocks = null!;
    private StateLockBehavior<SampleState.SampleAction, Unit> _behavior = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the behavior with one semaphore as the lock of the sample state.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _semaphore = new SemaphoreSlim(1, 1);
        _stateLocks = new StateLocks();
        _stateLocks.LockByStateType[typeof(SampleState)] = _semaphore;
        _behavior = new StateLockBehavior<SampleState.SampleAction, Unit>(_stateLocks);
    }

    /// <summary>
    /// Disposes the semaphore.
    /// </summary>
    [TestCleanup]
    public void Cleanup() =>
        _semaphore.Dispose();

    /// <summary>
    /// Checks that the State project declares the state lock behavior for every action in the <see cref="ClientPipeline"/>.
    /// </summary>
    [TestMethod]
    public void StateLockBehavior_ShouldWrapEveryAction_WhenTheStateProjectIsUsed()
    {
        var declared = typeof(StateLockBehavior<,>).Assembly.GetCustomAttributes<MediatorBehaviorAttribute>()
            .Any(attribute => attribute.BehaviorType == typeof(StateLockBehavior<,>)
                && attribute.Scope == typeof(ClientPipeline));

        Assert.IsTrue(declared);
    }

    /// <summary>
    /// Checks that a second action on the same state runs only after the first one finishes.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldLetTheSecondActionWait_WhenTheFirstActionIsStillRunningAsync()
    {
        var firstMayFinish = new TaskCompletionSource();
        var secondHasRun = false;

        var first = _behavior.Handle(
            new SampleState.SampleAction(),
            async (_, _) =>
            {
                await firstMayFinish.Task;
                return Unit.Value;
            },
            TestContext.CancellationToken);
        var second = _behavior.Handle(
            new SampleState.SampleAction(),
            (_, _) =>
            {
                secondHasRun = true;
                return Unit.ValueTask;
            },
            TestContext.CancellationToken);
        var secondHasRunWhileFirstRan = secondHasRun;
        firstMayFinish.SetResult();
        _ = await first;
        _ = await second;

        Assert.IsFalse(secondHasRunWhileFirstRan);
        Assert.IsTrue(secondHasRun);
    }

    /// <summary>
    /// Checks that the semaphore is free again when the handler throws.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldReleaseTheSemaphore_WhenTheHandlerThrowsAsync()
    {
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _behavior.Handle(
            new SampleState.SampleAction(),
            (_, _) => throw new InvalidOperationException(),
            TestContext.CancellationToken).AsTask());

        Assert.AreEqual(1, _semaphore.CurrentCount);
    }

    /// <summary>
    /// Checks that an action in a class inside the state holds the lock of that state while it runs.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldHoldTheLockOfTheState_WhenTheActionIsInAClassInsideTheStateAsync()
    {
        var behavior = new StateLockBehavior<SampleState.SampleActions.NestedAction, Unit>(_stateLocks);
        var currentCountWhileRunning = _semaphore.CurrentCount;

        _ = await behavior.Handle(
            new SampleState.SampleActions.NestedAction(),
            (_, _) =>
            {
                currentCountWhileRunning = _semaphore.CurrentCount;
                return Unit.ValueTask;
            },
            TestContext.CancellationToken);

        Assert.AreEqual(0, currentCountWhileRunning);
    }

    /// <summary>
    /// Checks that an action type that isn't nested in a state throws.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldThrow_WhenTheActionTypeIsNotNestedInAStateAsync()
    {
        var behavior = new StateLockBehavior<IAction, Unit>(_stateLocks);

        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => behavior.Handle(
            new SampleState.SampleAction(),
            (_, _) => Unit.ValueTask,
            TestContext.CancellationToken).AsTask());
    }

    private abstract class SampleState : State<SampleState>
    {
        public sealed record SampleAction : IAction;

        public static class SampleActions
        {
            public sealed record NestedAction : IAction;
        }
    }
}
