using System.Diagnostics;
using System.Reflection;
using AutoFixture;
using FantasyInformator.State.Behaviors;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Behaviors;

/// <summary>
/// Tests <see cref="TraceBehavior{TAction, TResponse}"/>.
/// </summary>
[TestClass]
public class TraceBehaviorTests
{
    private Fixture _fixture = null!;
    private TraceBehavior<SampleState.SampleAction, Unit> _behavior = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the Fixture and the behavior.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _behavior = new TraceBehavior<SampleState.SampleAction, Unit>();
    }

    /// <summary>
    /// Checks that the State project declares the trace behavior for every action in the <see cref="ClientPipeline"/>.
    /// </summary>
    [TestMethod]
    public void TraceBehavior_ShouldWrapEveryAction_WhenTheStateProjectIsUsed()
    {
        var declared = typeof(TraceBehavior<,>).Assembly.GetCustomAttributes<MediatorBehaviorAttribute>()
            .Any(attribute => attribute.BehaviorType == typeof(TraceBehavior<,>)
                && attribute.Scope == typeof(ClientPipeline));

        Assert.IsTrue(declared);
    }

    /// <summary>
    /// Checks that the handler runs in an activity named after the action, such as SampleAction.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldRunTheHandlerInAnActivityNamedAfterTheAction_WhenCalledAsync()
    {
        Activity? running = null;

        _ = await _behavior.Handle(
            CreateAction(),
            _ =>
            {
                running = Activity.Current;
                return Unit.Task;
            },
            TestContext.CancellationToken);

        Assert.AreEqual(nameof(SampleState.SampleAction), running?.OperationName);
    }

    /// <summary>
    /// Checks that an action gets a new trace, not the trace of the activity that already runs.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldStartANewTrace_WhenNoActionRunsAsync()
    {
        using var connection = new Activity(_fixture.Create<string>()).Start();
        Activity? running = null;

        _ = await _behavior.Handle(
            CreateAction(),
            _ =>
            {
                running = Activity.Current;
                return Unit.Task;
            },
            TestContext.CancellationToken);

        Assert.AreNotEqual(connection.TraceId, running?.TraceId);
    }

    /// <summary>
    /// Checks that two actions that run at the same time get different traces.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldGiveEachActionItsOwnTrace_WhenTwoRunSideBySideAsync()
    {
        using var connection = new Activity(_fixture.Create<string>()).Start();
        var bothStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = 0;
        var traceIds = new ActivityTraceId?[2];

        // Returns a handler that waits until both actions have started, so they run at the same time.
        RequestHandlerDelegate<Unit> HoldUntilBothStarted(int index) => async _ =>
        {
            traceIds[index] = Activity.Current?.TraceId;
            if (Interlocked.Increment(ref started) == 2)
            {
                bothStarted.SetResult();
            }

            await bothStarted.Task;
            return Unit.Value;
        };

        _ = await Task.WhenAll(
            _behavior.Handle(CreateAction(), HoldUntilBothStarted(0), TestContext.CancellationToken),
            _behavior.Handle(CreateAction(), HoldUntilBothStarted(1), TestContext.CancellationToken));

        Assert.AreNotEqual(traceIds[0], traceIds[1]);
    }

    /// <summary>
    /// Checks that an action sent from inside another action stays in the trace of that action.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldStayInTheTraceOfTheRunningAction_WhenAnotherActionRunsAsync()
    {
        Activity? outer = null;
        Activity? inner = null;

        _ = await _behavior.Handle(
            CreateAction(),
            async _ =>
            {
                outer = Activity.Current;
                return await _behavior.Handle(
                    CreateAction(),
                    _ =>
                    {
                        inner = Activity.Current;
                        return Unit.Task;
                    },
                    TestContext.CancellationToken);
            },
            TestContext.CancellationToken);

        Assert.AreEqual(outer?.TraceId, inner?.TraceId);
    }

    private static SampleState.SampleAction CreateAction() => new();

    // A stand-in state with one action, since TimeWarp only accepts an action nested in a state.
    private sealed class SampleState : State<SampleState>
    {
        // Holds no data, so there is nothing to reset.
        public override void Initialize() { }

        public sealed record SampleAction : IAction;
    }
}
