using System.Reflection;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Behaviors;

/// <summary>
/// Tests <see cref="UncaughtExceptionBehavior{TAction, TResponse}"/>.
/// </summary>
[TestClass]
public class UncaughtExceptionBehaviorTests
{
    private ISender<ClientPipeline> _sender = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _sender = Substitute.For<ISender<ClientPipeline>>();

    /// <summary>
    /// Checks that the State project declares the behavior for every action in the <see cref="ClientPipeline"/>.
    /// </summary>
    [TestMethod]
    public void UncaughtExceptionBehavior_ShouldWrapEveryAction_WhenTheStateProjectIsUsed()
    {
        var declared = typeof(UncaughtExceptionBehavior<,>).Assembly.GetCustomAttributes<MediatorBehaviorAttribute>()
            .Any(attribute => attribute.BehaviorType == typeof(UncaughtExceptionBehavior<,>)
                && attribute.Scope == typeof(ClientPipeline));

        Assert.IsTrue(declared);
    }

    /// <summary>
    /// Checks that a handler that ends normally pins no notice.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSendNoAction_WhenTheHandlerEndsNormallyAsync()
    {
        var behavior = new UncaughtExceptionBehavior<SampleState.SampleAction, Unit>(_sender);

        _ = await behavior.Handle(new SampleState.SampleAction(), _ => Unit.Task, TestContext.CancellationToken);

        Assert.IsEmpty(_sender.ReceivedCalls());
    }

    /// <summary>
    /// Checks that a handler that throws pins one Critical notice that names the action and the exception.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldPinCriticalWithActionAndExceptionName_WhenTheHandlerThrowsAsync()
    {
        var behavior = new UncaughtExceptionBehavior<SampleState.SampleAction, Unit>(_sender);

        _ = await behavior.Handle(
            new SampleState.SampleAction(),
            _ => throw new InvalidOperationException("TestMessage"),
            TestContext.CancellationToken);

        await _sender.Received(1).Send(
            Arg.Is<NoticeState.PinNoticeAction>(action =>
                action.Notice.Severity == NoticeLevel.Critical
                && action.Notice.Message.Contains(nameof(SampleState.SampleAction), StringComparison.Ordinal)
                && action.Notice.Message.Contains(typeof(InvalidOperationException).FullName!, StringComparison.Ordinal)),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an exception of the action that pins a notice still throws, so it doesn't pin again forever.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldThrow_WhenThePinNoticeHandlerThrowsAsync()
    {
        var behavior = new UncaughtExceptionBehavior<NoticeState.PinNoticeAction, Unit>(_sender);
        var notice = new Notice(NoticeLevel.Error, "TestHeader", "TestMessage", ShowToUser: true, Exception: null);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => behavior.Handle(
            new NoticeState.PinNoticeAction(notice),
            _ => throw new InvalidOperationException("TestMessage"),
            TestContext.CancellationToken));

        Assert.IsEmpty(_sender.ReceivedCalls());
    }

    private sealed class SampleState : State<SampleState>
    {
        public override void Initialize() { }

        public sealed record SampleAction : IAction;
    }
}
