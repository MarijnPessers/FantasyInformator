using AutoFixture;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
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
    private TextLengthService _service = null!;

    /// <summary>
    /// Makes the service with three texts, settings without limited calls and a stand-in limited-call register that
    /// knows no last-call times.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _sharedSettings = new SharedSettings();
        _texts = [.. fixture.CreateMany<string>(TextCount)];
        _service = new TextLengthService(
            _texts,
            Options.Create(_sharedSettings),
            Substitute.For<ILimitedCallRegister>());
    }

    /// <summary>
    /// Checks that the service returns the mapped data of the external call when its call name isn't in the settings.
    /// </summary>
    [TestMethod]
    public async Task GetDataAsync_ShouldReturnMappedData_WhenCallNameIsNotInSettings()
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
    /// A limited-call service whose external call gives <paramref name="texts"/> and whose mapping gives their
    /// lengths.
    /// </summary>
    private sealed class TextLengthService(
        IReadOnlyList<string> texts,
        IOptions<SharedSettings> sharedSettings,
        ILimitedCallRegister limitedCallRegister)
        : LimitedCallService(sharedSettings, limitedCallRegister)
    {
        public Task<(IReadOnlyList<int> Data, DateTime Timestamp)?> GetTextLengthsAsync(
            CancellationToken cancellationToken) =>
            GetDataAsync<IReadOnlyList<string>, int>(
                _ => Task.FromResult(texts),
                unmapped => [.. unmapped.Select(text => text.Length)],
                cancellationToken);
    }
}
