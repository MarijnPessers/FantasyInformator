using FantasyInformator.Shared.Notices;

namespace FantasyInformator.State.Settings;

/// <summary>
/// The settings the State project needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class StateSettings
{
    public const string SectionName = "State";

    /// <summary>
    /// The lowest severity a notice needs for its stack trace to be logged with it.
    /// </summary>
    public NoticeLevel IncludeStackTracingLevel { get; set; } = NoticeLevel.Warning;
}
