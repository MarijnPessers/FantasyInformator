using AutoFixture;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Logic.LimitedCalls;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.LimitedCalls;

/// <summary>
/// Tests <see cref="LimitedCallProxy"/> around a stand-in service that throws a <see cref="LimitedCallException"/> or
/// returns data.
/// </summary>
[TestClass]
public sealed class LimitedCallProxyTests(TestContext testContext)
{
    private const string CallName = "TestCallName";

    private Fixture _fixture = null!;
    private IDataService _service = null!;
    private ILastApiCallService _lastApiCallService = null!;
    private INoticeBoard _noticeBoard = null!;
    private IDataService _proxy = null!;

    /// <summary>
    /// Makes the proxy around stand-ins for the service, the last API call service and the notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _service = Substitute.For<IDataService>();
        _lastApiCallService = Substitute.For<ILastApiCallService>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _proxy = (IDataService)LimitedCallProxy.Create(
            typeof(IDataService),
            _service,
            _lastApiCallService,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the proxy returns the data of a service that doesn't throw.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnTheData_WhenTheServiceDoesNotThrow()
    {
        var data = CreateData();
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(data);

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.AreEqual(data, result);
    }

    /// <summary>
    /// Checks that the proxy loads the last-call time of the call name in the exception.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldLoadTheLastCallTime_WhenTheServiceThrowsWithACallName()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken)
            .Returns(CreateLimitedCallFailure(CallName), Task.FromResult(CreateData()));
        _ = _lastApiCallService.LoadLastCallTimeAsync(CallName, testContext.CancellationToken).Returns(true);

        _ = await _proxy.GetDataAsync(testContext.CancellationToken);

        _ = await _lastApiCallService.Received(1).LoadLastCallTimeAsync(CallName, testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the proxy calls the service again after the last-call time is loaded, and returns its data.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnTheDataOfTheSecondCall_WhenTheLastCallTimeIsLoaded()
    {
        var data = CreateData();
        _ = _service.GetDataAsync(testContext.CancellationToken)
            .Returns(CreateLimitedCallFailure(CallName), Task.FromResult(data));
        _ = _lastApiCallService.LoadLastCallTimeAsync(CallName, testContext.CancellationToken).Returns(true);

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.AreEqual(data, result);
    }

    /// <summary>
    /// Checks that the proxy returns null when the last-call time isn't loaded.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenTheLastCallTimeIsNotLoaded()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(CallName));
        _ = _lastApiCallService.LoadLastCallTimeAsync(CallName, testContext.CancellationToken).Returns(false);

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that a second <see cref="LimitedCallException"/> after the last-call time is loaded throws.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldThrow_WhenTheServiceThrowsAgainAfterTheLastCallTimeIsLoaded()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(CallName));
        _ = _lastApiCallService.LoadLastCallTimeAsync(CallName, testContext.CancellationToken).Returns(true);

        _ = await Assert.ThrowsAsync<LimitedCallException>(
            () => _proxy.GetDataAsync(testContext.CancellationToken));
    }

    /// <summary>
    /// Checks that an exception without a call name pins one critical notice.
    /// </summary>
    [TestMethod]
    [DataRow((string?)null)]
    [DataRow("")]
    [DataRow(" ")]
    public async Task GetDataAsync_ShouldPinACriticalNotice_WhenTheExceptionHasNoCallName(string? callName)
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(callName));

        _ = await _proxy.GetDataAsync(testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
    }

    /// <summary>
    /// Checks that the proxy returns null when the exception has no call name.
    /// </summary>
    [TestMethod]
    [DataRow((string?)null)]
    [DataRow("")]
    [DataRow(" ")]
    public async Task GetDataAsync_ShouldReturnNull_WhenTheExceptionHasNoCallName(string? callName)
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(callName));

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    private (IReadOnlyList<int> Data, DateTime Timestamp)? CreateData() =>
        (_fixture.CreateMany<int>(3).ToList(), _fixture.Create<DateTime>());

    private static Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> CreateLimitedCallFailure(string? callName) =>
        Task.FromException<(IReadOnlyList<int> Data, DateTime Timestamp)?>(
            callName is null
                ? new LimitedCallException("The last-call time isn't known yet.")
                : new LimitedCallException(callName, "The last-call time isn't known yet."));

    /// <summary>
    /// The service the proxy stands in for; public, so the proxy can implement it.
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Returns the data with its timestamp, or null when that fails.
        /// </summary>
        Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetDataAsync(CancellationToken cancellationToken);
    }
}
