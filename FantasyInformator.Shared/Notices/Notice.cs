using System.Diagnostics;

namespace FantasyInformator.Shared.Notices;

/// <summary>
/// What happened during an action, for the user and for the log. All notices of one action carry the same
/// <see cref="TraceId"/>, so they can be shown together.
/// </summary>
public record Notice(
    NoticeLevel Severity,
    string Header,
    string Message,
    bool ShowToUser,
    Exception? Exception)
{
    /// <summary>
    /// When the notice was made. A test that checks the time sets its own.
    /// </summary>
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// The name of the action that was running when the notice was made, or <see langword="null"/> when none was.
    /// </summary>
    public string? ActivityName { get; } = Activity.Current?.OperationName;

    /// <summary>
    /// The trace of the action that was running when the notice was made, or <see langword="null"/> when none was.
    /// </summary>
    public ActivityTraceId? TraceId { get; } = Activity.Current?.TraceId;
}
