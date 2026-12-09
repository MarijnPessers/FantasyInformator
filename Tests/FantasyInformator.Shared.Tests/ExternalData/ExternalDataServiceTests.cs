using System.Net;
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
    /// Checks that the service returns no data when the external call gets an answer outside the 200 range.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNoData_WhenAnswerIsOutside200Range()
    {
        var result = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage", null, HttpStatusCode.ServiceUnavailable),
            testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Value.Data);
    }

    /// <summary>
    /// Checks that the service pins an error when the external call gets an answer outside the 200 range.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinError_WhenAnswerIsOutside200Range()
    {
        _ = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage", null, HttpStatusCode.ServiceUnavailable),
            testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that the service doesn't catch an <see cref="HttpRequestException"/> that has no status code, because
    /// that is no answer.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldThrow_WhenHttpRequestExceptionHasNoStatusCode() => _ = await Assert.ThrowsExactlyAsync<HttpRequestException>(
            () => _service.GetTestDataAsync(
                _ => throw new HttpRequestException("TestMessage"),
                testContext.CancellationToken));

    /// <summary>
    /// Checks that the service returns the data of the external call as it is, with no notice, when the external call
    /// succeeds.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnRawData_WhenExternalCallSucceeds()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult(RawData),
            testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreEqual(RawData, result.Value.Data);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that the service returns the mapped models with the time of the data when mapping succeeds.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnModelsWithTimestamp_WhenMappingSucceeds()
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        var result = _service.MapTestData((RawData, timestamp), data => [data!]);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual([RawData], result.Value.Models.ToList());
        Assert.AreEqual(timestamp, result.Value.Timestamp);
    }

    /// <summary>
    /// Checks that the service returns null, without a notice, when there is no data to map.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnNullWithoutNotice_WhenResultIsNull()
    {
        var result = _service.MapTestData(null, data => [data!]);

        Assert.IsNull(result);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that the service returns null when a required value is empty.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnNull_WhenRequiredValueIsEmpty()
    {
        var result = _service.MapTestData(
            (RawData, DateTime.UtcNow),
            _ => throw new ArgumentException("TestMessage"));

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service returns null when a mapper can't map.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnNull_WhenMapperThrowsMappingException()
    {
        var result = _service.MapTestData(
            (RawData, DateTime.UtcNow),
            _ => throw new MappingException("TestMessage"));

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins an error when mapping fails.
    /// </summary>
    [TestMethod]
    public void Map_ShouldPinError_WhenMappingFails()
    {
        _ = _service.MapTestData(
            (RawData, DateTime.UtcNow),
            _ => throw new MappingException("TestMessage"));

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// A service whose external call is given by the test.
    /// </summary>
    private sealed class TestService(INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
    {
        public (IReadOnlyList<string> Models, DateTime Timestamp)? MapTestData(
            (string? Data, DateTime Timestamp)? result,
            Func<string?, IReadOnlyList<string>> map) =>
            Map(result, map);

        public Task<(string? Data, DateTime Timestamp)?> GetTestDataAsync(
            Func<CancellationToken, Task<string>> externalCall,
            CancellationToken cancellationToken) =>
            GetDataAsync(externalCall, cancellationToken);
    }
}
