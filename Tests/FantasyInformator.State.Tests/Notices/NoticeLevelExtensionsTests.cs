using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Notices;
using Microsoft.Extensions.Logging;

namespace FantasyInformator.State.Tests.Notices;

/// <summary>
/// Tests <see cref="NoticeLevelExtensions"/>.
/// </summary>
[TestClass]
public class NoticeLevelExtensionsTests
{
    /// <summary>
    /// Checks that each notice level gives its log level, such as <see cref="LogLevel.Information"/> for a success.
    /// </summary>
    [TestMethod]
    [DataRow(NoticeLevel.Debug, LogLevel.Debug)]
    [DataRow(NoticeLevel.Information, LogLevel.Information)]
    [DataRow(NoticeLevel.Success, LogLevel.Information)]
    [DataRow(NoticeLevel.Warning, LogLevel.Warning)]
    [DataRow(NoticeLevel.Error, LogLevel.Error)]
    [DataRow(NoticeLevel.Critical, LogLevel.Critical)]
    public void ToLogLevel_ShouldGiveTheLogLevelOfTheLevel_WhenCalled(
        NoticeLevel noticeLevel,
        LogLevel expectedLogLevel) =>
        Assert.AreEqual(expectedLogLevel, noticeLevel.ToLogLevel());

    /// <summary>
    /// Checks that a number that isn't a notice level throws.
    /// </summary>
    [TestMethod]
    public void ToLogLevel_ShouldThrow_WhenTheLevelDoesNotExist()
    {
        const NoticeLevel unknownLevel = (NoticeLevel)int.MaxValue;

        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = unknownLevel.ToLogLevel());
    }
}
