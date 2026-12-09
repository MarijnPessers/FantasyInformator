using System.Diagnostics;

namespace FantasyInformator.Shared.SessionRecords.Notices;

/// <summary>
/// What happened during an action, for the user and for the log.
/// </summary>
public record Notice(
    NoticeLevel Severity,
    string Header,
    string Message,
    bool ShowToUser,
    Exception? Exception)
{
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// The data that goes with the notice, such as the JSON that couldn't be written to a file, or
    /// <see langword="null"/> when there is none.
    /// </summary>
    public string? Data { get; init; }

    /// <summary>
    /// The name of the action that was running when the notice was made, or <see langword="null"/> when none was.
    /// </summary>
    public string? ActionName { get; } = Activity.Current?.OperationName;

    public ActivityTraceId? TraceId { get; } = Activity.Current?.TraceId;

    /// <summary>
    /// The stack trace of the code that made the notice, without the constructor of <see cref="Notice"/>.
    /// </summary>
    public string StackTrace { get; } = new StackTrace(1, true).ToString();
}
