using FantasyInformator.App.Components.Styling;
using FantasyInformator.Shared.Notices;

namespace FantasyInformator.App.Tests.Components.Styling;

[TestClass]
public class NoticeLevelExtensionsTests
{
    [TestMethod]
    [DataRow(NoticeLevel.Debug, ColorVariant.Secondary)]
    [DataRow(NoticeLevel.Information, ColorVariant.Info)]
    [DataRow(NoticeLevel.Success, ColorVariant.Success)]
    [DataRow(NoticeLevel.Warning, ColorVariant.Warning)]
    [DataRow(NoticeLevel.Error, ColorVariant.Danger)]
    public void ToColorVariant_ShouldGiveTheColorOfTheLevel_WhenCalled(
        NoticeLevel noticeLevel,
        ColorVariant expectedColorVariant) =>
        Assert.AreEqual(expectedColorVariant, noticeLevel.ToColorVariant());
}
