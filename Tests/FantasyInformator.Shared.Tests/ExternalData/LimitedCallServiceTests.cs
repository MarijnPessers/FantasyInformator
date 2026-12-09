using AutoFixture;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="LimitedCallService"/>.
/// </summary>
[TestClass]
public sealed class LimitedCallServiceTests(TestContext testContext)
{
    private const int TextCount = 3;
    private const string DataFolder = "TestDataFolder";

    private static readonly string CallName =
        $"{typeof(TextService).FullName}.{nameof(TextService.GetTextsAsync)}";

    private SharedSettings _sharedSettings = null!;
    private List<string> _texts = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private ITextFileWriter _textFileWriter = null!;
    private INoticeBoard _noticeBoard = null!;
    private TextService _service = null!;

    /// <summary>
    /// Makes the service with three texts, settings with a data folder and without limited calls, a stand-in
    /// limited-call register that knows no last-call times, a stand-in file writer and a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _sharedSettings = new SharedSettings { LimitedCallDataFolder = DataFolder };
        _texts = [.. fixture.CreateMany<string>(TextCount)];
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _textFileWriter = Substitute.For<ITextFileWriter>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new TextService(
            _texts,
            Options.Create(_sharedSettings),
            _limitedCallRegister,
            _textFileWriter,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns the data of the external call when its call name isn't in the settings.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenCallNameIsNotInSettings()
    {
        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts, result.Value.Data);
    }

    /// <summary>
    /// Checks that the service throws a <see cref="LimitedCallException"/> with its call name when the register
    /// doesn't know the last-call time.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldThrowLimitedCallException_WhenLastCallTimeIsUnknown()
    {
        _sharedSettings.LimitedCalls.Add(new LimitedCallSettings { CallName = CallName });

        var exception = await Assert.ThrowsExactlyAsync<LimitedCallException>(
            () => _service.GetTextsAsync(testContext.CancellationToken));

        Assert.AreEqual(CallName, exception.CallName);
    }

    /// <summary>
    /// Checks that the service returns null when the timespan hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenTimespanHasNotPassed()
    {
        SetLastCallWithinTimespan();

        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins a warning when the timespan hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinWarning_WhenTimespanHasNotPassed()
    {
        SetLastCallWithinTimespan();

        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the service returns the data of the external call when the timespan has passed since the
    /// last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenTimespanHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts, result.Value.Data);
    }

    /// <summary>
    /// Checks that the service writes no file when its call name isn't in the settings.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteNoFile_WhenCallNameIsNotInSettings()
    {
        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        await _textFileWriter.DidNotReceive().WriteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service writes no file when the timespan hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteNoFile_WhenTimespanHasNotPassed()
    {
        SetLastCallWithinTimespan();

        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        await _textFileWriter.DidNotReceive().WriteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service writes the file of its call name in the data folder, with the texts and the timestamp
    /// in it, when the timespan has passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteFileWithData_WhenTimespanHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        await _textFileWriter.Received(1).WriteAsync(
            Path.Combine(DataFolder, $"{CallName}.json"),
            Arg.Is<string>(json =>
                json.Contains(nameof(LimitedCallFile<>.Timestamp), StringComparison.Ordinal)
                && json.Contains(nameof(LimitedCallFile<>.Data), StringComparison.Ordinal)
                && _texts.All(text => json.Contains(text, StringComparison.Ordinal))),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service adds its call name to the limited calls with unsaved data when the file is written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldAddLimitedCallWithUnsavedData_WhenFileIsWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));

        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(CallName);
    }

    /// <summary>
    /// Checks that the service returns null when the file can't be written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenFileCantBeWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail();

        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins a critical notice that holds the JSON in its data when the file can't be written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinCriticalWithJson_WhenFileCantBeWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail();

        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Critical
            && notice.Data != null
            && _texts.All(text => notice.Data.Contains(text, StringComparison.Ordinal))));
    }

    /// <summary>
    /// Checks that the service doesn't add its call name to the limited calls with unsaved data when the file can't be
    /// written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldNotAddLimitedCallWithUnsavedData_WhenFileCantBeWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail();

        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        _limitedCallRegister.DidNotReceive().AddLimitedCallWithUnsavedData(Arg.Any<string>());
    }

    /// <summary>
    /// Lets the file writer throw an <see cref="IOException"/>.
    /// </summary>
    private void SetWriteToFail() =>
        _ = _textFileWriter
            .WriteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new IOException("TestMessage")));

    /// <summary>
    /// Adds the call name with a timespan of 1 day to the settings, and lets the register give a last call of 1
    /// minute ago.
    /// </summary>
    private void SetLastCallWithinTimespan() => SetLastCall(TimeSpan.FromMinutes(1));

    /// <summary>
    /// Adds the call name with a timespan of 1 day to the settings, and lets the register give a last call of
    /// <paramref name="timeSinceLastCall"/> ago.
    /// </summary>
    private void SetLastCall(TimeSpan timeSinceLastCall)
    {
        _sharedSettings.LimitedCalls.Add(
            new LimitedCallSettings { CallName = CallName, Timespan = TimeSpan.FromDays(1) });
        var lastCallUtc = DateTime.UtcNow - timeSinceLastCall;
        _ = _limitedCallRegister.TryGetLastCallTime(CallName, out Arg.Any<DateTime>()).Returns(callInfo =>
        {
            callInfo[1] = lastCallUtc;
            return true;
        });
    }

    /// <summary>
    /// A limited-call service whose external call gives <paramref name="texts"/>.
    /// </summary>
    private sealed class TextService(
        IReadOnlyList<string> texts,
        IOptions<SharedSettings> sharedSettings,
        ILimitedCallRegister limitedCallRegister,
        ITextFileWriter textFileWriter,
        INoticeBoard noticeBoard)
        : LimitedCallService(sharedSettings, limitedCallRegister, textFileWriter, noticeBoard)
    {
        public Task<(IReadOnlyList<string>? Data, DateTime Timestamp)?> GetTextsAsync(
            CancellationToken cancellationToken) =>
            GetDataAsync(
                _ => Task.FromResult(texts),
                cancellationToken);
    }
}
