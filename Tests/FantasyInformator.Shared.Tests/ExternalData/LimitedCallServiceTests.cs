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

    private static readonly string CallerName =
        $"{typeof(TextService).FullName}.{nameof(TextService.GetLimitedTextsAsync)}";

    private List<string> _texts = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private ITextFileWriter _textFileWriter = null!;
    private INoticeBoard _noticeBoard = null!;
    private TextService _service = null!;

    /// <summary>
    /// Makes the service with three texts, settings with a data folder, a stand-in limited-call register that knows no
    /// last-call times, a stand-in file writer and a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _texts = [.. fixture.CreateMany<string>(TextCount)];
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _textFileWriter = Substitute.For<ITextFileWriter>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new TextService(
            _texts,
            Options.Create(new SharedSettings { LimitedCallDataFolder = DataFolder }),
            _limitedCallRegister,
            _textFileWriter,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns the data of the external call when the calling method has no
    /// <see cref="LimitedCallAttribute"/>.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenMethodHasNoAttribute()
    {
        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts, result.Value.Data);
    }

    /// <summary>
    /// Checks that the service throws a <see cref="LimitedCallException"/> with its caller name when the register
    /// doesn't know the last-call time.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldThrowLimitedCallException_WhenLastCallTimeIsUnknown()
    {
        var exception = await Assert.ThrowsExactlyAsync<LimitedCallException>(
            () => _service.GetLimitedTextsAsync(testContext.CancellationToken));

        Assert.AreEqual(CallerName, exception.CallerName);
    }

    /// <summary>
    /// Checks that the service returns null when the timeout hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenTimeoutHasNotPassed()
    {
        SetLastCallWithinTimeout();

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins a warning when the timeout hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinWarning_WhenTimeoutHasNotPassed()
    {
        SetLastCallWithinTimeout();

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the service returns the data of the external call when the timeout has passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenTimeoutHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts, result.Value.Data);
    }

    /// <summary>
    /// Checks that the service writes no file when the calling method has no <see cref="LimitedCallAttribute"/>.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteNoFile_WhenMethodHasNoAttribute()
    {
        _ = await _service.GetTextsAsync(testContext.CancellationToken);

        await _textFileWriter.DidNotReceive().WriteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service writes no file when the timeout hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteNoFile_WhenTimeoutHasNotPassed()
    {
        SetLastCallWithinTimeout();

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        await _textFileWriter.DidNotReceive().WriteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service writes the file of its caller name in the data folder, with the texts and the timestamp
    /// in it, when the timeout has passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteFileWithData_WhenTimeoutHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        await _textFileWriter.Received(1).WriteAsync(
            Path.Combine(DataFolder, $"{CallerName}.json"),
            Arg.Is<string>(json =>
                json.Contains(nameof(LimitedCallFile<>.Timestamp), StringComparison.Ordinal)
                && json.Contains(nameof(LimitedCallFile<>.Data), StringComparison.Ordinal)
                && _texts.All(text => json.Contains(text, StringComparison.Ordinal))),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service adds its caller name to the limited calls with unsaved data when the file is written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldAddLimitedCallWithUnsavedData_WhenFileIsWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(CallerName);
    }

    /// <summary>
    /// Checks that the service returns null when the file can't be written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenFileCantBeWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail();

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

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

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Critical
            && notice.Data != null
            && _texts.All(text => notice.Data.Contains(text, StringComparison.Ordinal))));
    }

    /// <summary>
    /// Checks that the service doesn't add its caller name to the limited calls with unsaved data when the file can't be
    /// written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldNotAddLimitedCallWithUnsavedData_WhenFileCantBeWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail();

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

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
    /// Lets the register give a last call of 1 minute ago, within the timeout of 1 day.
    /// </summary>
    private void SetLastCallWithinTimeout() => SetLastCall(TimeSpan.FromMinutes(1));

    /// <summary>
    /// Lets the register give a last call of <paramref name="timeSinceLastCall"/> ago.
    /// </summary>
    private void SetLastCall(TimeSpan timeSinceLastCall)
    {
        var lastCallUtc = DateTime.UtcNow - timeSinceLastCall;
        _ = _limitedCallRegister.TryGetLastCallTime(CallerName, out Arg.Any<DateTime>()).Returns(callInfo =>
        {
            callInfo[1] = lastCallUtc;
            return true;
        });
    }

    /// <summary>
    /// A limited-call service whose external calls give <paramref name="texts"/>: one method without and one with
    /// <see cref="LimitedCallAttribute"/>, with a timeout of 1 day.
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

        [LimitedCall]
        public Task<(IReadOnlyList<string>? Data, DateTime Timestamp)?> GetLimitedTextsAsync(
            CancellationToken cancellationToken) =>
            GetDataAsync(
                _ => Task.FromResult(texts),
                cancellationToken);
    }
}
