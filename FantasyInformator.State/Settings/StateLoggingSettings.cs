using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.State.Settings;

/// <summary>
/// The logging settings of the State project, read from the <see cref="SectionName"/> section.
/// </summary>
public class StateLoggingSettings
{
    public const string SectionName = "StateLogging";

    /// <summary>
    /// The lowest severity a notice needs for its stack trace to be logged with it.
    /// </summary>
    public NoticeLevel IncludeStackTracingLevel { get; set; } = NoticeLevel.Warning;
}
