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
    /// Checks that the service returns an empty list when the external call gets an answer outside the 200 range.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnEmptyList_WhenAnswerIsOutside200Range()
    {
        var result = await _service.GetTestDataAsync(
            _ => throw new HttpRequestException("TestMessage", null, HttpStatusCode.ServiceUnavailable),
            testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.IsEmpty(result.Value.Data);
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
    public async Task GetDataAsync_ShouldThrow_WhenHttpRequestExceptionHasNoStatusCode()
    {
        _ = await Assert.ThrowsExactlyAsync<HttpRequestException>(
            () => _service.GetTestDataAsync(
                _ => throw new HttpRequestException("TestMessage"),
                testContext.CancellationToken));
    }

    /// <summary>
    /// Checks that the service returns the data of the external call, with no notice, when the external call succeeds.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenExternalCallSucceeds()
    {
        var result = await _service.GetTestDataAsync(
            _ => Task.FromResult<IReadOnlyList<int>>([1, 2, 3]),
            testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(new List<int> { 1, 2, 3 }, result.Value.Data);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// A service whose external call is given by the test.
    /// </summary>
    private sealed class TestService(INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
    {
        public Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetTestDataAsync(
            Func<CancellationToken, Task<IReadOnlyList<int>>> externalCall,
            CancellationToken cancellationToken) =>
            GetDataAsync(externalCall, cancellationToken);
    }
}
