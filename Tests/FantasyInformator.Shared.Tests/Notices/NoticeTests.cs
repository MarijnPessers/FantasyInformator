using System.Diagnostics;
using AutoFixture;
using FantasyInformator.Shared.Notices;

namespace FantasyInformator.Shared.Tests.Notices;

[TestClass]
public class NoticeTests
{
    private Fixture _fixture = null!;

    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    [TestMethod]
    public void CreatedUtc_ShouldBeTheTimeTheNoticeWasMade_WhenNotSet()
    {
        var before = DateTime.UtcNow;

        var notice = CreateNotice();

        var after = DateTime.UtcNow;
        Assert.IsTrue(notice.CreatedUtc >= before && notice.CreatedUtc <= after);
        Assert.AreEqual(DateTimeKind.Utc, notice.CreatedUtc.Kind);
    }

    [TestMethod]
    public void TraceId_ShouldBeTheTraceIdOfTheRunningActivity_WhenAnActivityRuns()
    {
        using var activity = new Activity(_fixture.Create<string>()).Start();

        var notice = CreateNotice();

        Assert.AreEqual(activity.TraceId, notice.TraceId);
    }

    [TestMethod]
    public void TraceId_ShouldBeNull_WhenNoActivityRuns()
    {
        Activity.Current = null;

        var notice = CreateNotice();

        Assert.IsNull(notice.TraceId);
    }

    [TestMethod]
    public void ActivityName_ShouldBeTheNameOfTheRunningActivity_WhenAnActivityRuns()
    {
        using var activity = new Activity(_fixture.Create<string>()).Start();

        var notice = CreateNotice();

        Assert.AreEqual(activity.OperationName, notice.ActivityName);
    }

    [TestMethod]
    public void ActivityName_ShouldBeNull_WhenNoActivityRuns()
    {
        Activity.Current = null;

        var notice = CreateNotice();

        Assert.IsNull(notice.ActivityName);
    }

    private Notice CreateNotice() =>
        new(
            _fixture.Create<NoticeLevel>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<bool>(),
            new InvalidOperationException());
}
