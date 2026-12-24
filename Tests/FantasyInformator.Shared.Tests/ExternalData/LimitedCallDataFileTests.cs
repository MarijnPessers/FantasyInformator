using System.Text.Json;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="LimitedCallDataFile"/>.
/// </summary>
[TestClass]
public sealed class LimitedCallDataFileTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private ITextFileReader _textFileReader = null!;
    private LimitedCallDataFile _limitedCallDataFile = null!;

    /// <summary>
    /// Makes the data file with stand-ins for the file reader and the file writer.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _textFileReader = Substitute.For<ITextFileReader>();
        _limitedCallDataFile = new LimitedCallDataFile(
            Options.Create(new SharedSettings { LimitedCallDataFolder = "TestDataFolder" }),
            _textFileReader,
            Substitute.For<ITextFileWriter>());
    }

    /// <summary>
    /// Checks that the timestamp in the data file is returned.
    /// </summary>
    [TestMethod]
    public async Task ReadTimestampAsync_ShouldReturnTimestamp_WhenFileIsValid()
    {
        var timestamp = new DateTime(2020, 2, 3, 4, 5, 6, DateTimeKind.Utc);
        SetFileText(JsonSerializer.Serialize(new { Data = "TestData", Timestamp = timestamp }));

        var result = await _limitedCallDataFile.ReadTimestampAsync(CallerName, testContext.CancellationToken);

        Assert.AreEqual(timestamp, result);
    }

    /// <summary>
    /// Checks that null is returned when the text is empty, broken or has no timestamp.
    /// </summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("{")]
    [DataRow("null")]
    [DataRow(/*lang=json,strict*/ """{"Data":"TestData"}""")]
    public async Task ReadTimestampAsync_ShouldReturnNull_WhenTextHasNoTimestamp(string text)
    {
        SetFileText(text);

        var result = await _limitedCallDataFile.ReadTimestampAsync(CallerName, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that null is returned when the file can't be read.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IOException))]
    [DataRow(typeof(UnauthorizedAccessException))]
    public async Task ReadTimestampAsync_ShouldReturnNull_WhenFileCannotBeRead(Type exceptionType)
    {
        _ = _textFileReader.ReadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .ThrowsAsync((Exception)Activator.CreateInstance(exceptionType)!);

        var result = await _limitedCallDataFile.ReadTimestampAsync(CallerName, testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Sets the text the file reader returns.
    /// </summary>
    private void SetFileText(string text) =>
        _ = _textFileReader.ReadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(text);
}
