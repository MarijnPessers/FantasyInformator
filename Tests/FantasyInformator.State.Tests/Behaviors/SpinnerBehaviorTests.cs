using System.Reflection;
using FantasyInformator.State.Abstractions;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Behaviors;

/// <summary>
/// Tests <see cref="SpinnerBehavior{TAction, TResponse}"/>.
/// </summary>
[TestClass]
public class SpinnerBehaviorTests
{
    private const string Message = "Connecting to database";

    private ISender<ClientPipeline> _sender = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _sender = Substitute.For<ISender<ClientPipeline>>();

    /// <summary>
    /// Checks that the State project declares the spinner behavior for every action in the <see cref="ClientPipeline"/>.
    /// </summary>
    [TestMethod]
    public void SpinnerBehavior_ShouldWrapEveryAction_WhenTheStateProjectIsUsed()
    {
        var declared = typeof(SpinnerBehavior<,>).Assembly.GetCustomAttributes<MediatorBehaviorAttribute>()
            .Any(attribute => attribute.BehaviorType == typeof(SpinnerBehavior<,>)
                && attribute.Scope == typeof(ClientPipeline));

        Assert.IsTrue(declared);
    }

    /// <summary>
    /// Checks that a spinner action sends one <see cref="SpinnerState.SpinnerStartAction"/> with its message.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldStartASpinnerWithTheActionMessage_WhenTheActionIsASpinnerActionAsync()
    {
        var behavior = new SpinnerBehavior<SampleState.SpinnerSampleAction, Unit>(_sender);

        _ = await behavior.Handle(new SampleState.SpinnerSampleAction(Message), _ => Unit.Task,
            TestContext.CancellationToken);

        await _sender.Received(1).Send(
            Arg.Is<SpinnerState.SpinnerStartAction>(action => action.Message == Message),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that a <see cref="SpinnerState.SpinnerEndAction"/> is sent when the handler throws.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldEndTheSpinner_WhenTheHandlerThrowsAsync()
    {
        var behavior = new SpinnerBehavior<SampleState.SpinnerSampleAction, Unit>(_sender);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => behavior.Handle(
            new SampleState.SpinnerSampleAction(Message),
            _ => throw new InvalidOperationException(),
            TestContext.CancellationToken));

        await _sender.Received(1).Send(Arg.Any<SpinnerState.SpinnerEndAction>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an action that is no spinner action sends nothing.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSendNoAction_WhenTheActionIsNoSpinnerActionAsync()
    {
        var behavior = new SpinnerBehavior<SampleState.PlainSampleAction, Unit>(_sender);

        _ = await behavior.Handle(new SampleState.PlainSampleAction(), _ => Unit.Task, TestContext.CancellationToken);

        Assert.IsEmpty(_sender.ReceivedCalls());
    }

    private sealed class SampleState : State<SampleState>
    {
        public override void Initialize() { }

        public sealed record SpinnerSampleAction(string? SpinnerMessage) : ISpinnerAction;

        public sealed record PlainSampleAction : IAction;
    }
}
