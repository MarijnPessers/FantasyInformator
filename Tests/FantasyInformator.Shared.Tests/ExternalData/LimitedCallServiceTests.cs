using System.Text.Json;
using AutoFixture;
using FantasyInformator.Shared.Attributes;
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
    private const string FileText = "TestFileText";
    private const string LeagueInstanceExternalId = "TestLeagueInstanceExternalId";

    private static readonly string CallerName =
        $"{typeof(TextService).FullName}.{nameof(TextService.GetLimitedTextsAsync)}";

    private string _answerText = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private ITextFileReader _textFileReader = null!;
    private ITextFileWriter _textFileWriter = null!;
    private INoticeBoard _noticeBoard = null!;
    private TextService _service = null!;

    /// <summary>
    /// Makes the service with an answer text of three texts, a data file in a data folder, and stand-ins for the
    /// limited-call register, the file reader, the file writer and the notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _answerText = JsonSerializer.Serialize(fixture.CreateMany<string>(TextCount));
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _textFileReader = Substitute.For<ITextFileReader>();
        _textFileWriter = Substitute.For<ITextFileWriter>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new TextService(
            _answerText,
            _limitedCallRegister,
            new LimitedCallDataFile(
                Options.Create(new SharedSettings { LimitedCallDataFolder = DataFolder }),
                _textFileReader,
                _textFileWriter),
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns null and pins a critical notice when the calling method has no
    /// <see cref="LimitedCallAttribute"/>.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNullAndPinCritical_WhenMethodHasNoAttribute()
    {
        var result = await _service.GetTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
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
    /// Checks that the service returns the models of the external call with its caller name when the timeout has
    /// passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnModelsWithCallerName_WhenTimeoutHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(LeagueInstanceExternalId, result.LeagueInstanceExternalId);
        Assert.AreSequenceEqual([_answerText], result.Data.ToList());
        Assert.AreEqual(CallerName, result.CallerName);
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
    /// Checks that the service writes the file of its caller name in the data folder, with the unchanged answer text
    /// and the timestamp in it, when the timeout has passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteFileWithData_WhenTimeoutHasPassed()
    {
        SetLastCall(TimeSpan.FromDays(2));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        await _textFileWriter.Received(1).WriteAsync(
            Path.Combine(DataFolder, $"{CallerName}.json"),
            Arg.Is<string>(json => HoldsAnswerText(json)),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service adds its caller name and a time to the limited calls with unsaved data when the file is
    /// written.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldAddLimitedCallWithUnsavedData_WhenFileIsWritten()
    {
        SetLastCall(TimeSpan.FromDays(2));

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _limitedCallRegister.Received(1).AddLimitedCallWithUnsavedData(
            CallerName,
            Arg.Is<DateTime?>(receivedAtUtc => receivedAtUtc != null));
    }

    /// <summary>
    /// Checks that the service returns null when the file can't be written.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public async Task GetDataAsync_ShouldReturnNull_WhenFileCantBeWritten(Type exceptionType)
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail(exceptionType);

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins a critical notice that holds the JSON in its data when the file can't be written.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public async Task GetDataAsync_ShouldPinCriticalWithJson_WhenFileCantBeWritten(Type exceptionType)
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail(exceptionType);

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Critical
            && notice.Data != null
            && HoldsAnswerText(notice.Data)));
    }

    /// <summary>
    /// Checks that the service doesn't add its caller name to the limited calls with unsaved data when the file can't be
    /// written.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public async Task GetDataAsync_ShouldNotAddLimitedCallWithUnsavedData_WhenFileCantBeWritten(Type exceptionType)
    {
        SetLastCall(TimeSpan.FromDays(2));
        SetWriteToFail(exceptionType);

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _limitedCallRegister.DidNotReceive().AddLimitedCallWithUnsavedData(Arg.Any<string>(), Arg.Any<DateTime?>());
    }

    /// <summary>
    /// Checks that the service returns null and pins an error when the answer text can't be converted.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNullAndPinError_WhenAnswerTextCantBeConverted()
    {
        SetLastCall(TimeSpan.FromDays(2));
        _service.ConvertException = new JsonException("TestMessage");

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that the service returns the data, timestamp and caller name of the data file, without a last-call time.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnDataOfFile_WhenDataFileExists()
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        SetDataFile(timestamp);

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([FileText], result.Data.ToList());
        Assert.AreEqual(timestamp, result.Timestamp);
        Assert.AreEqual(CallerName, result.CallerName);
    }

    /// <summary>
    /// Checks that the service pins only a warning when there is a data file.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinOnlyWarning_WhenDataFileExists()
    {
        SetDataFile(DateTime.UtcNow);

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Any<Notice>());
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the service writes no file when there is a data file.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldWriteNoFile_WhenDataFileExists()
    {
        SetDataFile(DateTime.UtcNow);

        _ = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        await _textFileWriter.DidNotReceive().WriteAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the service returns null and pins an error with the file text when that text is no imported data.
    /// </summary>
    [TestMethod]
    [DataRow("TestBrokenJson")]
    [DataRow("null")]
    [DataRow("{}")]
    [DataRow(/*lang=json,strict*/ """{"Data":null,"Timestamp":"2026-01-02T03:04:05Z","CallerName":null}""")]
    public async Task GetDataAsync_ShouldReturnNullAndPinErrorWithFileText_WhenDataFileIsBroken(string fileText)
    {
        SetDataFileText(Task.FromResult(fileText));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Error && notice.Data == fileText));
    }

    /// <summary>
    /// Checks that the service returns null and pins an error when the data file can't be opened.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public async Task GetDataAsync_ShouldReturnNullAndPinError_WhenDataFileCantBeOpened(Type exceptionType)
    {
        SetDataFileText(Task.FromException<string>((Exception)Activator.CreateInstance(exceptionType)!));

        var result = await _service.GetLimitedTextsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that the service deletes the file of the caller name in the data folder.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldDeleteFile_WhenCallerNameIsGiven()
    {
        SetDataFile(DateTime.UtcNow);

        _service.CleanUpLimitedCallData(CallerName);

        _textFileWriter.Received(1).Delete(Path.Combine(DataFolder, $"{CallerName}.json"));
    }

    /// <summary>
    /// Checks that the service deletes no file when there is no caller name.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldDeleteNoFile_WhenCallerNameIsNull()
    {
        _service.CleanUpLimitedCallData(null);

        _textFileWriter.DidNotReceive().Delete(Arg.Any<string>());
    }

    /// <summary>
    /// Checks that the service pins a warning when the file can't be deleted.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public void CleanUpLimitedCallData_ShouldPinWarning_WhenFileCantBeDeleted(Type exceptionType)
    {
        SetDataFile(DateTime.UtcNow);
        SetDeleteToFail((Exception)Activator.CreateInstance(exceptionType)!);

        _service.CleanUpLimitedCallData(CallerName);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the service removes the caller name from the limited calls with unsaved data when the file is
    /// deleted.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldRemoveLimitedCallWithUnsavedData_WhenFileIsDeleted()
    {
        SetDataFile(DateTime.UtcNow);

        _service.CleanUpLimitedCallData(CallerName);

        _limitedCallRegister.Received(1).RemoveLimitedCallWithUnsavedData(CallerName);
    }

    /// <summary>
    /// Checks that the service pins a warning and deletes nothing when the file doesn't exist.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldPinWarningAndDeleteNoFile_WhenFileDoesNotExist()
    {
        _service.CleanUpLimitedCallData(CallerName);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
        _textFileWriter.DidNotReceive().Delete(Arg.Any<string>());
    }

    /// <summary>
    /// Checks that the service removes the caller name from the limited calls with unsaved data when the file doesn't
    /// exist.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldRemoveLimitedCallWithUnsavedData_WhenFileDoesNotExist()
    {
        _service.CleanUpLimitedCallData(CallerName);

        _limitedCallRegister.Received(1).RemoveLimitedCallWithUnsavedData(CallerName);
    }

    /// <summary>
    /// Checks that the service doesn't remove the caller name from the limited calls with unsaved data when the file
    /// can't be deleted.
    /// </summary>
    [TestMethod]
    public void CleanUpLimitedCallData_ShouldNotRemoveLimitedCallWithUnsavedData_WhenFileCantBeDeleted()
    {
        SetDataFile(DateTime.UtcNow);
        SetDeleteToFail(new IOException("TestMessage"));

        _service.CleanUpLimitedCallData(CallerName);

        _limitedCallRegister.DidNotReceive().RemoveLimitedCallWithUnsavedData(Arg.Any<string>());
    }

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
    /// Lets the file reader find a data file that holds the file text and a timestamp.
    /// </summary>
    private void SetDataFile(DateTime timestamp) =>
        SetDataFileText(Task.FromResult(
            JsonSerializer.Serialize(new ImportedData<string>([FileText], timestamp, CallerName: null))));

    /// <summary>
    /// Lets the file reader find a data file and give the result of a task when it reads that file.
    /// </summary>
    private void SetDataFileText(Task<string> readTask)
    {
        var path = Path.Combine(DataFolder, $"{CallerName}.json");
        _ = _textFileReader.Exists(path).Returns(true);
        _ = _textFileReader.ReadAsync(path, Arg.Any<CancellationToken>()).Returns(readTask);
    }

    /// <summary>
    /// Returns whether <paramref name="json"/> is an <see cref="ImportedData{T}"/> that holds only the answer text.
    /// </summary>
    private bool HoldsAnswerText(string json) =>
        JsonSerializer.Deserialize<ImportedData<string>>(json) is { } importedData
        && importedData.Data.SequenceEqual([_answerText])
        && importedData.CallerName is null;

    /// <summary>
    /// Lets the file writer throw an <paramref name="exceptionType"/>.
    /// </summary>
    private void SetWriteToFail(Type exceptionType) =>
        _ = _textFileWriter
            .WriteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException((Exception)Activator.CreateInstance(exceptionType)!));

    /// <summary>
    /// Lets the file writer throw <paramref name="exception"/> when it deletes a file.
    /// </summary>
    private void SetDeleteToFail(Exception exception) =>
        _textFileWriter
            .When(textFileWriter => textFileWriter.Delete(Arg.Any<string>()))
            .Do(_ => throw exception);

    /// <summary>
    /// A limited-call service whose external calls give <paramref name="answerText"/>, converted and mapped unchanged,
    /// with a timeout of 1 day.
    /// </summary>
    private sealed class TextService(
        string answerText,
        ILimitedCallRegister limitedCallRegister,
        ILimitedCallDataFile limitedCallDataFile,
        INoticeBoard noticeBoard)
        : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard)
    {
        /// <summary>
        /// The exception the limited call throws while it converts the answer text, or null to let the converting work.
        /// </summary>
        public JsonException? ConvertException { get; set; }

        public Task<ImportedData<string>?> GetTextsAsync(CancellationToken cancellationToken) =>
            GetDataAsync<string, string>(
                _ => Task.FromResult(answerText),
                text => [text],
                texts => texts,
                string.Empty,
                cancellationToken);

        [LimitedCall("TestDataName", "TestLoadInstruction")]
        public Task<ImportedData<string>?> GetLimitedTextsAsync(CancellationToken cancellationToken) =>
            GetDataAsync(
                _ => Task.FromResult(answerText),
                ConvertText,
                texts => texts,
                LeagueInstanceExternalId,
                cancellationToken);

        /// <summary>
        /// Returns a list with only <paramref name="text"/>, or throws the exception in ConvertException when it's set.
        /// </summary>
        private IReadOnlyList<string> ConvertText(string text) =>
            ConvertException is null ? [text] : throw ConvertException;
    }
}
