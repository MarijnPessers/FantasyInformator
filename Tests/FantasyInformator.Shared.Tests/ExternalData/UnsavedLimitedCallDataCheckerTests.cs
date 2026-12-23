using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="UnsavedLimitedCallDataChecker"/>.
/// </summary>
[TestClass]
public sealed class UnsavedLimitedCallDataCheckerTests(TestContext testContext)
{
    private const string DataName = "TestDataName";

    private static readonly string CallerName =
        $"{typeof(TestUnsavedDataService).FullName}.{nameof(TestUnsavedDataService.GetLimitedAsync)}";

    private static readonly DateTime ReceivedAtUtc = new(2020, 2, 3, 4, 5, 6, DateTimeKind.Utc);

    private ILimitedCallDataFile _limitedCallDataFile = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private INoticeBoard _noticeBoard = null!;
    private UnsavedLimitedCallDataChecker _checker = null!;

    /// <summary>
    /// Makes the checker with stand-ins for the data file, the limited-call register and the notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _limitedCallDataFile = Substitute.For<ILimitedCallDataFile>();
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _checker = new UnsavedLimitedCallDataChecker(
            new LimitedCallerNames(),
            _limitedCallDataFile,
            _limitedCallRegister,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that only the limited call with a data file is registered, with the time in that file.
    /// </summary>
    [TestMethod]
    public async Task RegisterLimitedCallsWithUnsavedDataAsync_ShouldRegisterOnlyThatCall_WhenOneCallHasADataFile()
    {
        _ = _limitedCallDataFile.Exists(CallerName).Returns(true);
        _ = _limitedCallDataFile.ReadTimestampAsync(CallerName, testContext.CancellationToken).Returns(ReceivedAtUtc);

        await _checker.RegisterLimitedCallsWithUnsavedDataAsync(testContext.CancellationToken);

        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(Arg.Any<string>(), Arg.Any<DateTime?>());
        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(CallerName, ReceivedAtUtc);
    }

    /// <summary>
    /// Checks that one warning with the data name is pinned when one limited call has a data file.
    /// </summary>
    [TestMethod]
    public async Task RegisterLimitedCallsWithUnsavedDataAsync_ShouldPinOneWarning_WhenOneCallHasADataFile()
    {
        _ = _limitedCallDataFile.Exists(CallerName).Returns(true);

        await _checker.RegisterLimitedCallsWithUnsavedDataAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Any<Notice>());
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Warning
            && notice.Message.Contains(DataName, StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that nothing is registered or pinned when no limited call has a data file.
    /// </summary>
    [TestMethod]
    public async Task RegisterLimitedCallsWithUnsavedDataAsync_ShouldRegisterAndPinNothing_WhenNoCallHasADataFile()
    {
        await _checker.RegisterLimitedCallsWithUnsavedDataAsync(testContext.CancellationToken);

        _limitedCallRegister.DidNotReceive().AddLimitedCallWithUnsavedData(Arg.Any<string>(), Arg.Any<DateTime?>());
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// A service with one limited call.
    /// </summary>
    public sealed class TestUnsavedDataService(
        ILimitedCallRegister limitedCallRegister,
        ILimitedCallDataFile limitedCallDataFile,
        INoticeBoard noticeBoard)
        : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard)
    {
        /// <summary>
        /// Does nothing.
        /// </summary>
        [LimitedCall(DataName, "TestLoadInstruction")]
        public static Task GetLimitedAsync() => Task.CompletedTask;
    }
}
