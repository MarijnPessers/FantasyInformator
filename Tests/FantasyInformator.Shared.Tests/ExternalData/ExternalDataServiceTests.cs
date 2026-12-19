using System.Net;
using System.Text.Json;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="ExternalDataService"/>.
/// </summary>
[TestClass]
public sealed class ExternalDataServiceTests(TestContext testContext)
{
    private const string RawData = "TestRawData";

    private INoticeBoard _noticeBoard = null!;
    private TestService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new TestService(_noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns no models when the external call gets an answer outside the 200 range.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNoModels_WhenAnswerIsOutside200Range()
    {
        var result = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage", null, HttpStatusCode.ServiceUnavailable),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsEmpty(result.Data);
    }

    /// <summary>
    /// Checks that the service pins an error when the external call gets an answer outside the 200 range.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinError_WhenAnswerIsOutside200Range()
    {
        _ = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage", null, HttpStatusCode.ServiceUnavailable),
            cancellationToken: testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that the service returns null and pins a critical notice when an <see cref="HttpRequestException"/> has
    /// no status code, because that is no answer.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNullAndPinCritical_WhenHttpRequestExceptionHasNoStatusCode()
    {
        var result = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage"),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
    }

    /// <summary>
    /// Checks that the service returns null and pins a warning when the external call times out or is cancelled.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNullAndPinWarning_WhenExternalCallIsCancelled()
    {
        var result = await _service.GetTestDataAsync(
            _ => throw new TaskCanceledException(),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNull(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the service returns the converted and mapped models, without a notice and without a caller name,
    /// when the external call succeeds.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnModels_WhenExternalCallSucceeds()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([RawData], result.Data.ToList());
        Assert.IsNull(result.CallerName);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that the service returns null when the answer text can't be converted.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenConvertThrowsJsonException()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            convertRawData: _ => throw new JsonException("TestMessage"),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service returns null when a required value is empty.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenRequiredValueIsEmpty()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            mapExternalModels: _ => throw new ArgumentException("TestMessage"),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service returns null when a mapper can't map.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenMapperThrowsMappingException()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            mapExternalModels: _ => throw new MappingException("TestMessage"),
            cancellationToken: testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins an error when mapping fails.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinError_WhenMappingFails()
    {
        _ = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            mapExternalModels: _ => throw new MappingException("TestMessage"),
            cancellationToken: testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// A service whose external call, converting and mapping are given by the test; by default the answer text is
    /// converted and mapped unchanged.
    /// </summary>
    private sealed class TestService(INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
    {
        public Task<ImportedData<string>?> GetTestDataAsync(
            Func<CancellationToken, Task<string>> externalCall,
            Func<string, IReadOnlyList<string>>? convertRawData = null,
            Func<IReadOnlyList<string>, IReadOnlyList<string>>? mapExternalModels = null,
            CancellationToken cancellationToken = default) =>
            GetDataAsync(
                externalCall,
                convertRawData ?? (text => [text]),
                mapExternalModels ?? (models => models),
                cancellationToken);
    }
}
