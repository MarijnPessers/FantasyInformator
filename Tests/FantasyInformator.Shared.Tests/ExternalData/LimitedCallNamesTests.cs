using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="LimitedCallNames"/>.
/// </summary>
[TestClass]
public sealed class LimitedCallNamesTests
{
    private LimitedCallNames _limitedCallNames = null!;

    /// <summary>
    /// Makes the object that finds the call names.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _limitedCallNames = new LimitedCallNames();

    /// <summary>
    /// Checks that the call name of a method with <see cref="LimitedCallAttribute"/> is in the list.
    /// </summary>
    [TestMethod]
    public void CallNames_ShouldContainCallName_WhenMethodHasAttribute()
    {
        var callName =
            $"{typeof(TestLimitedCallService).FullName}.{nameof(TestLimitedCallService.GetDecoratedAsync)}";

        var callNames = _limitedCallNames.CallNames;

        Assert.Contains(callName, callNames);
    }

    /// <summary>
    /// Checks that the call name of a method without <see cref="LimitedCallAttribute"/> is not in the list.
    /// </summary>
    [TestMethod]
    public void CallNames_ShouldNotContainCallName_WhenMethodHasNoAttribute()
    {
        var callName =
            $"{typeof(TestLimitedCallService).FullName}.{nameof(TestLimitedCallService.GetPlainAsync)}";

        var callNames = _limitedCallNames.CallNames;

        Assert.DoesNotContain(callName, callNames);
    }

    /// <summary>
    /// Checks that a second request returns the same list as the first, so the search isn't made again.
    /// </summary>
    [TestMethod]
    public void CallNames_ShouldReturnSameList_WhenAskedTwice()
    {
        var firstCallNames = _limitedCallNames.CallNames;

        var secondCallNames = _limitedCallNames.CallNames;

        Assert.AreSame(firstCallNames, secondCallNames);
    }

    /// <summary>
    /// A limited-call service with one method that has <see cref="LimitedCallAttribute"/> and one that has not.
    /// </summary>
    public sealed class TestLimitedCallService(
        IOptions<SharedSettings> sharedSettings,
        ILimitedCallRegister limitedCallRegister,
        ITextFileWriter textFileWriter,
        INoticeBoard noticeBoard)
        : LimitedCallService(sharedSettings, limitedCallRegister, textFileWriter, noticeBoard)
    {
        [LimitedCall]
        public static Task GetDecoratedAsync() => Task.CompletedTask;

        public static Task GetPlainAsync() => Task.CompletedTask;
    }
}
