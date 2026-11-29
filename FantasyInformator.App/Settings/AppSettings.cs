using FantasyInformator.Shared.Notices;

namespace FantasyInformator.App.Settings;

/// <summary>
/// The settings the App needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class AppSettings
{
    public const string SectionName = "App";

    /// <summary>
    /// The lowest severity a notice needs to show as a toast. A notice marked to show to the user shows anyway.
    /// Success by default.
    /// </summary>
    public NoticeLevel DisplayLevel { get; set; } = NoticeLevel.Success;

    /// <summary>How long a toast stays before it disappears by itself. Five seconds by default.</summary>
    public TimeSpan ToastDuration { get; set; } = TimeSpan.FromSeconds(5);
}
