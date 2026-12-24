using AutoFixture;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Logic.LimitedCalls;
using FantasyInformator.Shared.CustomExceptions;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.LimitedCalls;

/// <summary>
/// Tests <see cref="LimitedCallProxy"/> around a stand-in service that throws a <see cref="LimitedCallException"/> or
/// returns data.
/// </summary>
[TestClass]
public sealed class LimitedCallProxyTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private Fixture _fixture = null!;
    private IDataService _service = null!;
    private ILastApiCallService _lastApiCallService = null!;
    private IDataService _proxy = null!;

    /// <summary>
    /// Makes the proxy around stand-ins for the service and the last API call service.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _service = Substitute.For<IDataService>();
        _lastApiCallService = Substitute.For<ILastApiCallService>();
        _proxy = (IDataService)LimitedCallProxy.Create(
            typeof(IDataService),
            _service,
            _lastApiCallService);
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
    /// Checks that the proxy loads the last-call time of the caller name in the exception.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldLoadTheLastCallTime_WhenTheServiceThrowsWithACallerName()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken)
            .Returns(CreateLimitedCallFailure(CallerName), Task.FromResult(CreateData()));
        _ = _lastApiCallService.LoadAsync(CallerName, testContext.CancellationToken).Returns(true);

        _ = await _proxy.GetDataAsync(testContext.CancellationToken);

        _ = await _lastApiCallService.Received(1).LoadAsync(CallerName, testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that the proxy calls the service again after the last-call time is loaded, and returns its data.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnTheDataOfTheSecondCall_WhenTheLastCallTimeIsLoaded()
    {
        var data = CreateData();
        _ = _service.GetDataAsync(testContext.CancellationToken)
            .Returns(CreateLimitedCallFailure(CallerName), Task.FromResult(data));
        _ = _lastApiCallService.LoadAsync(CallerName, testContext.CancellationToken).Returns(true);

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.AreEqual(data, result);
    }

    /// <summary>
    /// Checks that the proxy returns null when the last-call time isn't loaded.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenTheLastCallTimeIsNotLoaded()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(CallerName));
        _ = _lastApiCallService.LoadAsync(CallerName, testContext.CancellationToken).Returns(false);

        var result = await _proxy.GetDataAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that a second <see cref="LimitedCallException"/> after the last-call time is loaded throws.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldThrow_WhenTheServiceThrowsAgainAfterTheLastCallTimeIsLoaded()
    {
        _ = _service.GetDataAsync(testContext.CancellationToken).Returns(CreateLimitedCallFailure(CallerName));
        _ = _lastApiCallService.LoadAsync(CallerName, testContext.CancellationToken).Returns(true);

        _ = await Assert.ThrowsAsync<LimitedCallException>(
            () => _proxy.GetDataAsync(testContext.CancellationToken));
    }

    /// <summary>
    /// Checks that the proxy passes on a call to a method that returns nothing.
    /// </summary>
    [TestMethod]
    public void DeleteData_ShouldCallTheService_WhenTheMethodReturnsNothing()
    {
        var dataName = _fixture.Create<string>();

        _proxy.DeleteData(dataName);

        _service.Received(1).DeleteData(dataName);
    }

    /// <summary>
    /// Checks that the proxy loads the last-call time without a cancellation token when the call has no arguments.
    /// </summary>
    [TestMethod]
    public async Task InvokeAsync_ShouldLoadTheLastCallTime_WhenTheCallHasNoArguments()
    {
        var data = CreateData();
        var proxy = (LimitedCallProxy)LimitedCallProxy.Create(
            typeof(IDataService),
            _service,
            _lastApiCallService);
        var targetMethod = typeof(IDataService).GetMethod(nameof(IDataService.GetDataWithoutTokenAsync))!;
        _ = _service.GetDataWithoutTokenAsync()
            .Returns(CreateLimitedCallFailure(CallerName), Task.FromResult(data));
        _ = _lastApiCallService.LoadAsync(CallerName, CancellationToken.None).Returns(true);

        var result = await proxy.InvokeAsync<(IReadOnlyList<int> Data, DateTime Timestamp)?>(targetMethod, null);

        Assert.AreEqual(data, result);
        _ = await _lastApiCallService.Received(1).LoadAsync(CallerName, CancellationToken.None);
    }

    private (IReadOnlyList<int> Data, DateTime Timestamp)? CreateData() =>
        (_fixture.CreateMany<int>(3).ToList(), _fixture.Create<DateTime>());

    private static Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> CreateLimitedCallFailure(string callerName) =>
        Task.FromException<(IReadOnlyList<int> Data, DateTime Timestamp)?>(
            new LimitedCallException(callerName, "The last-call time isn't known yet."));

    /// <summary>
    /// The service the proxy stands in for; public, so the proxy can implement it.
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Returns the data with its timestamp, or null when that fails.
        /// </summary>
        Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetDataAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Returns the data with its timestamp, or null when that fails, and can't be cancelled.
        /// </summary>
        Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetDataWithoutTokenAsync();

        /// <summary>
        /// Deletes the data with the name <paramref name="dataName"/>.
        /// </summary>
        void DeleteData(string dataName);
    }
}
