using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;
using Polly.Timeout;

namespace FantasyInformator.Shared.Tests.ExternalCalls;

/// <summary>
/// Tests <see cref="TimeoutHandler"/>.
/// </summary>
[TestClass]
public sealed class TimeoutHandlerTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string Result = "TestResult";

    private INoticeBoard _noticeBoard = null!;

    /// <summary>
    /// Makes the stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _noticeBoard = Substitute.For<INoticeBoard>();

    /// <summary>
    /// Checks that the result of the get is returned, without a notice, when it ends normally.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldReturnResult_WhenGetEndsNormally()
    {
        var result = await TimeoutHandler.GetAsync(
            _ => Task.FromResult(Result),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.AreEqual(Result, result);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that null is returned and a Warning notice pinned when the get is cancelled.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldReturnNullAndPinWarning_WhenGetIsCancelled()
    {
        var result = await TimeoutHandler.GetAsync<string>(
            _ => throw new OperationCanceledException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that null is returned when the get times out, which <see cref="HttpClient"/> reports as a
    /// <see cref="TaskCanceledException"/>.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldReturnNull_WhenGetTimesOut()
    {
        var result = await TimeoutHandler.GetAsync<string>(
            _ => throw new TaskCanceledException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned and a Warning notice pinned when a Polly timeout stops the get.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldReturnNullAndPinWarning_WhenPollyTimeoutStopsGet()
    {
        var result = await TimeoutHandler.GetAsync<string>(
            _ => throw new TimeoutRejectedException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the notice names the class of the caller and the calling method when the caller is given.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven()
    {
        const string methodName = nameof(GetAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven);

        _ = await TimeoutHandler.GetAsync<string>(
            _ => throw new OperationCanceledException(),
            this,
            _noticeBoard,
            testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Message.Contains(
            $"{typeof(TimeoutHandlerTests).FullName}.{methodName}",
            StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that any other exception of the get still throws.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldThrow_WhenGetThrowsOtherException() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => TimeoutHandler.GetAsync<string>(
                _ => throw new InvalidOperationException("TestMessage"),
                CallerName,
                _noticeBoard,
                testContext.CancellationToken));

    /// <summary>
    /// Checks that the result of the command is returned, without a notice, when it ends normally.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnResult_WhenCommandEndsNormally()
    {
        var result = await TimeoutHandler.RunCommandAsync(
            _ => Task.FromResult(true),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsTrue(result);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that false is returned and a Warning notice pinned when the command is cancelled.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnFalseAndPinWarning_WhenCommandIsCancelled()
    {
        var result = await TimeoutHandler.RunCommandAsync(
            _ => throw new OperationCanceledException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that false is returned and a Warning notice pinned when a Polly timeout stops the command.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnFalseAndPinWarning_WhenPollyTimeoutStopsCommand()
    {
        var result = await TimeoutHandler.RunCommandAsync(
            _ => throw new TimeoutRejectedException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the notice names the class of the caller and the calling method when the caller is given.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven()
    {
        const string methodName = nameof(RunCommandAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven);

        _ = await TimeoutHandler.RunCommandAsync(
            _ => throw new OperationCanceledException(),
            this,
            _noticeBoard,
            testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Message.Contains(
            $"{typeof(TimeoutHandlerTests).FullName}.{methodName}",
            StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that any other exception of the command still throws.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldThrow_WhenCommandThrowsOtherException() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => TimeoutHandler.RunCommandAsync(
                _ => throw new InvalidOperationException("TestMessage"),
                CallerName,
                _noticeBoard,
                testContext.CancellationToken));
}
