using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Tests;

/// <summary>
/// A service with one limited call.
/// </summary>
public sealed class TestLimitedCallService(
    ILimitedCallRegister limitedCallRegister,
    ILimitedCallDataFile limitedCallDataFile,
    INoticeBoard noticeBoard)
    : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard)
{
    public const string DataName = "TestDataName";

    public const string LoadInstruction = "TestLoadInstruction";

    /// <summary>
    /// The caller name of the limited call.
    /// </summary>
    public static string CallerName => $"{typeof(TestLimitedCallService).FullName}.{nameof(GetTestDataAsync)}";

    /// <summary>
    /// The limited call, with a timeout of 1 day.
    /// </summary>
    [LimitedCall(DataName, LoadInstruction)]
    public static Task GetTestDataAsync() => Task.CompletedTask;
}
