using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="LimitedCallerNames"/>.
/// </summary>
[TestClass]
public sealed class LimitedCallerNamesTests
{
    private LimitedCallerNames _limitedCallerNames = null!;

    /// <summary>
    /// Makes the object that finds the caller names.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _limitedCallerNames = new LimitedCallerNames();

    /// <summary>
    /// Checks that the caller name of a method with <see cref="LimitedCallAttribute"/> is in the list.
    /// </summary>
    [TestMethod]
    public void CallerNames_ShouldContainCallerName_WhenMethodHasAttribute()
    {
        var callerName =
            $"{typeof(TestLimitedCallService).FullName}.{nameof(TestLimitedCallService.GetDecoratedAsync)}";

        var callerNames = _limitedCallerNames.CallerNames;

        Assert.Contains(callerName, callerNames);
    }

    /// <summary>
    /// Checks that the caller name of a method without <see cref="LimitedCallAttribute"/> is not in the list.
    /// </summary>
    [TestMethod]
    public void CallerNames_ShouldNotContainCallerName_WhenMethodHasNoAttribute()
    {
        var callerName =
            $"{typeof(TestLimitedCallService).FullName}.{nameof(TestLimitedCallService.GetPlainAsync)}";

        var callerNames = _limitedCallerNames.CallerNames;

        Assert.DoesNotContain(callerName, callerNames);
    }

    /// <summary>
    /// Checks that a second request returns the same list as the first, so the search isn't made again.
    /// </summary>
    [TestMethod]
    public void CallerNames_ShouldReturnSameList_WhenAskedTwice()
    {
        var firstCallerNames = _limitedCallerNames.CallerNames;

        var secondCallerNames = _limitedCallerNames.CallerNames;

        Assert.AreSame(firstCallerNames, secondCallerNames);
    }

    /// <summary>
    /// Checks that the attribute is returned for the caller name of its method.
    /// </summary>
    [TestMethod]
    public void FindLimitedCall_ShouldReturnAttribute_WhenMethodHasAttribute()
    {
        var callerName =
            $"{typeof(TestLimitedCallService).FullName}.{nameof(TestLimitedCallService.GetDecoratedAsync)}";

        var limitedCall = _limitedCallerNames.FindLimitedCall(callerName);

        Assert.IsNotNull(limitedCall);
        Assert.AreEqual("TestDataName", limitedCall.DataName);
        Assert.AreEqual("TestLoadInstruction", limitedCall.LoadInstruction);
    }

    /// <summary>
    /// Checks that null is returned for a caller name that no limited call has.
    /// </summary>
    [TestMethod]
    public void FindLimitedCall_ShouldReturnNull_WhenCallerNameIsUnknown() =>
        Assert.IsNull(_limitedCallerNames.FindLimitedCall("TestCallerName"));

    /// <summary>
    /// A limited-call service with one method that has <see cref="LimitedCallAttribute"/> and one that has not.
    /// </summary>
    public sealed class TestLimitedCallService(
        ILimitedCallRegister limitedCallRegister,
        ILimitedCallDataFile limitedCallDataFile,
        INoticeBoard noticeBoard)
        : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard)
    {
        [LimitedCall("TestDataName", "TestLoadInstruction")]
        public static Task GetDecoratedAsync() => Task.CompletedTask;

        public static Task GetPlainAsync() => Task.CompletedTask;
    }
}
