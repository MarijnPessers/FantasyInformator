using System.ComponentModel.DataAnnotations;

namespace FantasyInformator.Shared.Settings;

/// <summary>
/// The settings that more than one project needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class SharedSettings
{
    public const string SectionName = "Shared";

    /// <summary>
    /// Your Sleeper username: the user whose leagues are retrieved, and the owner that becomes the focus owner.
    /// </summary>
    [Required]
    public string SleeperUsername { get; set; } = string.Empty;
}
