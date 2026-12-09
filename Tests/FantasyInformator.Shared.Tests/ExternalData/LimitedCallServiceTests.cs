using AutoFixture;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.ExternalData;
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

    private static readonly string CallName =
        $"{typeof(TextLengthService).FullName}.{nameof(TextLengthService.GetTextLengthsAsync)}";

    private SharedSettings _sharedSettings = null!;
    private List<string> _texts = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private INoticeBoard _noticeBoard = null!;
    private TextLengthService _service = null!;

    /// <summary>
    /// Makes the service with three texts, settings without limited calls, a stand-in limited-call register that
    /// knows no last-call times and a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _sharedSettings = new SharedSettings();
        _texts = [.. fixture.CreateMany<string>(TextCount)];
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new TextLengthService(
            _texts,
            Options.Create(_sharedSettings),
            _limitedCallRegister,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns the data of the external call when its call name isn't in the settings.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnData_WhenCallNameIsNotInSettings()
    {
        var result = await _service.GetTextLengthsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts.Select(text => text.Length).ToList(), result.Value.Data);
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
            () => _service.GetTextLengthsAsync(testContext.CancellationToken));

        Assert.AreEqual(CallName, exception.CallName);
    }

    /// <summary>
    /// Checks that the service returns null when the timespan hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnNull_WhenTimespanHasNotPassed()
    {
        SetLastCallWithinTimespan();

        var result = await _service.GetTextLengthsAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service pins a warning when the timespan hasn't passed since the last call.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldPinWarning_WhenTimespanHasNotPassed()
    {
        SetLastCallWithinTimespan();

        _ = await _service.GetTextLengthsAsync(testContext.CancellationToken);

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

        var result = await _service.GetTextLengthsAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(_texts.Select(text => text.Length).ToList(), result.Value.Data);
    }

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
    /// A limited-call service whose external call gives the lengths of <paramref name="texts"/>.
    /// </summary>
    private sealed class TextLengthService(
        IReadOnlyList<string> texts,
        IOptions<SharedSettings> sharedSettings,
        ILimitedCallRegister limitedCallRegister,
        INoticeBoard noticeBoard)
        : LimitedCallService(sharedSettings, limitedCallRegister, noticeBoard)
    {
        public Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetTextLengthsAsync(
            CancellationToken cancellationToken) =>
            GetDataAsync(
                _ => Task.FromResult<IReadOnlyList<int>>([.. texts.Select(text => text.Length)]),
                cancellationToken);
    }
}
