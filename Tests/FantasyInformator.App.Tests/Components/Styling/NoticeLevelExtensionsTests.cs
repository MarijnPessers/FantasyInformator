using FantasyInformator.App.Components.Styling;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Tests.Components.Styling;

/// <summary>
/// Tests <see cref="NoticeLevelExtensions"/>.
/// </summary>
[TestClass]
public class NoticeLevelExtensionsTests
{
    /// <summary>
    /// Checks that each notice level gives its color, such as <see cref="ColorVariant.Danger"/> for an error.
    /// </summary>
    [TestMethod]
    [DataRow(NoticeLevel.Debug, ColorVariant.Secondary)]
    [DataRow(NoticeLevel.Information, ColorVariant.Info)]
    [DataRow(NoticeLevel.Success, ColorVariant.Success)]
    [DataRow(NoticeLevel.Warning, ColorVariant.Warning)]
    [DataRow(NoticeLevel.Error, ColorVariant.Danger)]
    [DataRow(NoticeLevel.Critical, ColorVariant.Dark)]
    public void ToColorVariant_ShouldGiveTheColorOfTheLevel_WhenCalled(
        NoticeLevel noticeLevel,
        ColorVariant expectedColorVariant) =>
        Assert.AreEqual(expectedColorVariant, noticeLevel.ToColorVariant());
}
