using System.Diagnostics;
using AutoFixture;
using FantasyInformator.Shared.Notices;

namespace FantasyInformator.Shared.Tests.Notices;

/// <summary>
/// Tests <see cref="Notice"/>.
/// </summary>
[TestClass]
public class NoticeTests
{
    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that a new notice gets the current UTC time as its created time.
    /// </summary>
    [TestMethod]
    public void CreatedUtc_ShouldBeTheTimeTheNoticeWasMade_WhenNotSet()
    {
        var before = DateTime.UtcNow;

        var notice = CreateNotice();

        var after = DateTime.UtcNow;
        Assert.IsTrue(notice.CreatedUtc >= before && notice.CreatedUtc <= after);
        Assert.AreEqual(DateTimeKind.Utc, notice.CreatedUtc.Kind);
    }

    /// <summary>
    /// Checks that a notice made while an activity runs gets the trace id of that activity.
    /// </summary>
    [TestMethod]
    public void TraceId_ShouldBeTheTraceIdOfTheRunningActivity_WhenAnActivityRuns()
    {
        using var activity = new Activity(_fixture.Create<string>()).Start();

        var notice = CreateNotice();

        Assert.AreEqual(activity.TraceId, notice.TraceId);
    }

    /// <summary>
    /// Checks that a notice made while no activity runs gets no trace id.
    /// </summary>
    [TestMethod]
    public void TraceId_ShouldBeNull_WhenNoActivityRuns()
    {
        Activity.Current = null;

        var notice = CreateNotice();

        Assert.IsNull(notice.TraceId);
    }

    /// <summary>
    /// Checks that a notice made while an activity runs gets the name of that activity.
    /// </summary>
    [TestMethod]
    public void ActivityName_ShouldBeTheNameOfTheRunningActivity_WhenAnActivityRuns()
    {
        using var activity = new Activity(_fixture.Create<string>()).Start();

        var notice = CreateNotice();

        Assert.AreEqual(activity.OperationName, notice.ActivityName);
    }

    /// <summary>
    /// Checks that a notice made while no activity runs gets no activity name.
    /// </summary>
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
