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
    void RegisterLimitedCallsWithUnsavedData();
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
    public void RegisterLimitedCallsWithUnsavedData()
    {
        foreach (var callerName in FindCallerNamesWithDataFile())
        {
            RegisterLimitedCallWithUnsavedData(callerName);
            PinDataNotSaved(callerName);
        }
    }

    /// <summary>
    /// Returns the caller name of each limited call that has a data file.
    /// </summary>
    private IReadOnlyList<string> FindCallerNamesWithDataFile() =>
        [.. limitedCallerNames.CallerNames.Where(limitedCallDataFile.Exists)];

    /// <summary>
    /// Registers that a limited call has unsaved data.
    /// </summary>
    private void RegisterLimitedCallWithUnsavedData(string callerName) =>
        limitedCallRegister.AddLimitedCallWithUnsavedData(callerName);

    /// <summary>
    /// Pins a Warning notice that the data of a limited call isn't saved yet.
    /// </summary>
    private void PinDataNotSaved(string callerName) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallDataUnsavedHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataNotSavedFormat, callerName),
            ShowToUser: true,
            Exception: null));
}
