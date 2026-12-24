using FantasyInformator.App.Components.Styling;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Tests.Components.Styling;

/// <summary>
/// Tests <see cref="NoticeLevelExtensions"/>.
/// </summary>
[TestClass]
public class NoticeLevelExtensionsTests
{
    private const NoticeLevel UnknownNoticeLevel = (NoticeLevel)99;

    /// <summary>
    /// Checks that each notice level gives the class for the color of its toast bar.
    /// </summary>
    [TestMethod]
    [DataRow(NoticeLevel.Debug, "border-l-dls-toast-debug")]
    [DataRow(NoticeLevel.Information, "border-l-dls-toast-information")]
    [DataRow(NoticeLevel.Success, "border-l-dls-toast-success")]
    [DataRow(NoticeLevel.Warning, "border-l-dls-toast-warning")]
    [DataRow(NoticeLevel.Error, "border-l-dls-toast-error")]
    [DataRow(NoticeLevel.Critical, "border-l-dls-toast-error")]
    public void ToToastBarColorClass_ShouldGiveTheClassOfTheLevel_WhenCalled(
        NoticeLevel noticeLevel,
        string expectedClass) =>
        Assert.AreEqual(expectedClass, noticeLevel.ToToastBarColorClass());

    /// <summary>
    /// Checks that a notice level that doesn't exist throws.
    /// </summary>
    [TestMethod]
    public void ToToastBarColorClass_ShouldThrow_WhenNoticeLevelDoesNotExist() =>
        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = UnknownNoticeLevel.ToToastBarColorClass());
}
