using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Settings;

/// <summary>
/// The settings the App needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class AppSettings
{
    public const string SectionName = "App";

    /// <summary>
    /// The lowest severity a notice needs to show as a toast.
    /// </summary>
    public NoticeLevel DisplayLevel { get; set; } = NoticeLevel.Success;

    /// <summary>
    /// How long a toast shows before it disappears.
    /// </summary>
    public TimeSpan ToastDuration { get; set; } = TimeSpan.FromSeconds(5);
}
