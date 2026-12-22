using System.Data.Common;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Polly.Timeout;

namespace FantasyInformator.Shared.Tests.ExternalCalls;

/// <summary>
/// Tests <see cref="ExternalCallHandler"/>.
/// </summary>
[TestClass]
public sealed class ExternalCallHandlerTests(TestContext testContext)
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
        var result = await ExternalCallHandler.GetAsync(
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
        var result = await ExternalCallHandler.GetAsync<string>(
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
        var result = await ExternalCallHandler.GetAsync<string>(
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
        var result = await ExternalCallHandler.GetAsync<string>(
            _ => throw new TimeoutRejectedException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that null is returned and a Critical notice pinned when the get gives a database error.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldReturnNullAndPinCritical_WhenGetGivesDatabaseError()
    {
        var result = await ExternalCallHandler.GetAsync<string>(
            _ => throw new TestDbException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
    }

    /// <summary>
    /// Checks that any other exception of the get still throws.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldThrow_WhenGetThrowsOtherException() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => ExternalCallHandler.GetAsync<string>(
                _ => throw new InvalidOperationException("TestMessage"),
                CallerName,
                _noticeBoard,
                testContext.CancellationToken));

    /// <summary>
    /// Checks that the notice names the class of the caller and the calling method when the caller is given.
    /// </summary>
    [TestMethod]
    public async Task GetAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven()
    {
        const string methodName = nameof(GetAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven);

        _ = await ExternalCallHandler.GetAsync<string>(
            _ => throw new OperationCanceledException(),
            this,
            _noticeBoard,
            testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Message.Contains(
            $"{typeof(ExternalCallHandlerTests).FullName}.{methodName}",
            StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that the result of the command is returned, without a notice, when it ends normally.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnResult_WhenCommandEndsNormally()
    {
        var result = await ExternalCallHandler.RunCommandAsync(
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
        var result = await ExternalCallHandler.RunCommandAsync(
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
        var result = await ExternalCallHandler.RunCommandAsync(
            _ => throw new TimeoutRejectedException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that false is returned and a Critical notice pinned when the command gives a database error.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnFalseAndPinCritical_WhenCommandGivesDatabaseError()
    {
        var result = await ExternalCallHandler.RunCommandAsync(
            _ => throw new TestDbException(),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
    }

    /// <summary>
    /// Checks that false is returned and an Error notice pinned when the save of the command fails.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldReturnFalseAndPinError_WhenTheSaveFails()
    {
        var result = await ExternalCallHandler.RunCommandAsync(
            _ => throw new DbUpdateException("TestMessage"),
            CallerName,
            _noticeBoard,
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that any other exception of the command still throws.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldThrow_WhenCommandThrowsOtherException() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => ExternalCallHandler.RunCommandAsync(
                _ => throw new InvalidOperationException("TestMessage"),
                CallerName,
                _noticeBoard,
                testContext.CancellationToken));

    /// <summary>
    /// Checks that the notice names the class of the caller and the calling method when the caller is given.
    /// </summary>
    [TestMethod]
    public async Task RunCommandAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven()
    {
        const string methodName = nameof(RunCommandAsync_ShouldNameCallerClassAndMethod_WhenCallerIsGiven);

        _ = await ExternalCallHandler.RunCommandAsync(
            _ => throw new OperationCanceledException(),
            this,
            _noticeBoard,
            testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Message.Contains(
            $"{typeof(ExternalCallHandlerTests).FullName}.{methodName}",
            StringComparison.Ordinal)));
    }

    private sealed class TestDbException : DbException
    {
        public TestDbException()
        {
        }

        public TestDbException(string message)
            : base(message)
        {
        }

        public TestDbException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
