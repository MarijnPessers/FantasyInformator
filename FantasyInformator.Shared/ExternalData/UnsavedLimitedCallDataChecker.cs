using System.Globalization;
using System.Text;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// Checks which limited calls have data that isn't saved yet.
/// </summary>
public interface IUnsavedLimitedCallDataChecker
{
    /// <summary>
    /// Registers each limited call with unsaved data and warns about it.
    /// </summary>
    Task RegisterLimitedCallsWithUnsavedDataAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Checks which limited calls have data that isn't saved yet.
/// </summary>
public class UnsavedLimitedCallDataChecker(
    LimitedCallerNames limitedCallerNames,
    ILimitedCallDataFile limitedCallDataFile,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard) : IUnsavedLimitedCallDataChecker
{
    private static readonly CompositeFormat LimitedCallDataNotSavedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataNotSavedMessage);

    /// <inheritdoc/>
    public async Task RegisterLimitedCallsWithUnsavedDataAsync(CancellationToken cancellationToken)
    {
        foreach (var callerName in FindCallerNamesWithDataFile())
        {
            await RegisterLimitedCallWithUnsavedDataAsync(callerName, cancellationToken);
            PinDataNotSaved(callerName);
        }
    }

    /// <summary>
    /// Returns the caller name of each limited call that has a data file.
    /// </summary>
    private IReadOnlyList<string> FindCallerNamesWithDataFile() =>
        [.. limitedCallerNames.CallerNames.Where(limitedCallDataFile.Exists)];

    /// <summary>
    /// Registers that a limited call has unsaved data, with the time in its data file.
    /// </summary>
    private async Task RegisterLimitedCallWithUnsavedDataAsync(
        string callerName,
        CancellationToken cancellationToken) =>
        limitedCallRegister.AddLimitedCallWithUnsavedData(
            callerName,
            await limitedCallDataFile.ReadTimestampAsync(callerName, cancellationToken));

    /// <summary>
    /// Pins a Warning notice that the data of a limited call isn't saved yet.
    /// </summary>
    private void PinDataNotSaved(string callerName) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallDataUnsavedHeader,
            string.Format(
                CultureInfo.CurrentCulture,
                LimitedCallDataNotSavedFormat,
                limitedCallerNames.FindLimitedCall(callerName)?.DataName),
            ShowToUser: true,
            Exception: null));
}
