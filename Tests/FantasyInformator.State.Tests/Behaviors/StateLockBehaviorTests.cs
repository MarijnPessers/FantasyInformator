using System.Reflection;
using FantasyInformator.State.Behaviors;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Behaviors;

[TestClass]
public class StateLockBehaviorTests
{
    private SemaphoreSlim _semaphore = null!;
    private StateLockBehavior<SampleState.SampleAction, Unit> _behavior = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void Initialize()
    {
        _semaphore = new SemaphoreSlim(1, 1);
        var store = Substitute.For<IStore>();
        _ = store.GetSemaphore(typeof(SampleState)).Returns(_semaphore);
        _behavior = new StateLockBehavior<SampleState.SampleAction, Unit>(store);
    }

    [TestCleanup]
    public void Cleanup() =>
        _semaphore.Dispose();

    [TestMethod]
    public void StateLockBehavior_ShouldWrapEveryAction_WhenTheStateProjectIsUsed()
    {
        var declared = typeof(StateLockBehavior<,>).Assembly.GetCustomAttributes<MediatorBehaviorAttribute>()
            .Any(attribute => attribute.BehaviorType == typeof(StateLockBehavior<,>)
                && attribute.Scope == typeof(ClientPipeline));

        Assert.IsTrue(declared);
    }

    [TestMethod]
    public async Task Handle_ShouldLetTheSecondActionWait_WhenTheFirstActionIsStillRunningAsync()
    {
        var firstMayFinish = new TaskCompletionSource();
        var secondHasRun = false;

        var first = _behavior.Handle(
            new SampleState.SampleAction(),
            async _ =>
            {
                await firstMayFinish.Task;
                return Unit.Value;
            },
            TestContext.CancellationToken);
        var second = _behavior.Handle(
            new SampleState.SampleAction(),
            _ =>
            {
                secondHasRun = true;
                return Unit.Task;
            },
            TestContext.CancellationToken);
        var secondHasRunWhileFirstRan = secondHasRun;
        firstMayFinish.SetResult();
        _ = await Task.WhenAll(first, second);

        Assert.IsFalse(secondHasRunWhileFirstRan);
        Assert.IsTrue(secondHasRun);
    }

    [TestMethod]
    public async Task Handle_ShouldReleaseTheSemaphore_WhenTheHandlerThrowsAsync()
    {
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _behavior.Handle(
            new SampleState.SampleAction(),
            _ => throw new InvalidOperationException(),
            TestContext.CancellationToken));

        Assert.AreEqual(1, _semaphore.CurrentCount);
    }

    private sealed class SampleState : State<SampleState>
    {
        public override void Initialize() { }

        public sealed record SampleAction : IAction;
    }
}
