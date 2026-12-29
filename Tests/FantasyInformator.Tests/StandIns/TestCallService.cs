using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// A service with one limited call and one ordinary call, which get no data.
/// </summary>
public sealed class TestCallService(
    ILimitedCallRegister limitedCallRegister,
    ILimitedCallDataFile limitedCallDataFile,
    INoticeBoard noticeBoard)
    : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard)
{
    /// <summary>
    /// The caller name of the limited call.
    /// </summary>
    public static string LimitedCallerName =>
        typeof(TestCallService).CreateCallerName(nameof(GetTestLimitedDataAsync));

    /// <summary>
    /// The caller name of the ordinary call.
    /// </summary>
    public static string OrdinaryCallerName =>
        typeof(TestCallService).CreateCallerName(nameof(GetTestOrdinaryDataAsync));

    /// <summary>
    /// The limited call, with a timeout of 1 day.
    /// </summary>
    [LimitedCall("TestDataName", "TestLoadInstruction")]
    public static Task<ImportedData<string>?> GetTestLimitedDataAsync() =>
        Task.FromResult<ImportedData<string>?>(null);

    /// <summary>
    /// The ordinary call.
    /// </summary>
    public static Task<ImportedData<string>?> GetTestOrdinaryDataAsync() =>
        Task.FromResult<ImportedData<string>?>(null);
}
