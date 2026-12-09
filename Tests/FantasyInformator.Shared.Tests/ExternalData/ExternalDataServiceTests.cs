using System.Net;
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
    /// A service whose external call is given by the test.
    /// </summary>
    private sealed class TestService(INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
    {
        public Task<(string? Data, DateTime Timestamp)?> GetTestDataAsync(
            Func<CancellationToken, Task<string>> externalCall,
            CancellationToken cancellationToken) =>
            GetDataAsync(externalCall, cancellationToken);
    }
}
