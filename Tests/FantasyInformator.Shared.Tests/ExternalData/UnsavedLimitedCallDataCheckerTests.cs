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
public sealed class UnsavedLimitedCallDataCheckerTests
{
    private static readonly string CallerName =
        $"{typeof(TestUnsavedDataService).FullName}.{nameof(TestUnsavedDataService.GetLimitedAsync)}";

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
    /// Checks that only the limited call with a data file is registered.
    /// </summary>
    [TestMethod]
    public void RegisterLimitedCallsWithUnsavedData_ShouldRegisterOnlyThatCall_WhenOneCallHasADataFile()
    {
        _ = _limitedCallDataFile.Exists(CallerName).Returns(true);

        _checker.RegisterLimitedCallsWithUnsavedData();

        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(Arg.Any<string>());
        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(CallerName);
    }

    /// <summary>
    /// Checks that one warning with the caller name is pinned when one limited call has a data file.
    /// </summary>
    [TestMethod]
    public void RegisterLimitedCallsWithUnsavedData_ShouldPinOneWarning_WhenOneCallHasADataFile()
    {
        _ = _limitedCallDataFile.Exists(CallerName).Returns(true);

        _checker.RegisterLimitedCallsWithUnsavedData();

        _noticeBoard.Received(1).Pin(Arg.Any<Notice>());
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Warning
            && notice.Message.Contains(CallerName, StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that nothing is registered or pinned when no limited call has a data file.
    /// </summary>
    [TestMethod]
    public void RegisterLimitedCallsWithUnsavedData_ShouldRegisterAndPinNothing_WhenNoCallHasADataFile()
    {
        _checker.RegisterLimitedCallsWithUnsavedData();

        _limitedCallRegister.DidNotReceive().AddLimitedCallWithUnsavedData(Arg.Any<string>());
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
        [LimitedCall]
        public static Task GetLimitedAsync() => Task.CompletedTask;
    }
}
