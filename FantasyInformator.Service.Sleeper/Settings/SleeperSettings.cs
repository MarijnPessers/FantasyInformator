using System.ComponentModel.DataAnnotations;

namespace FantasyInformator.Service.Sleeper.Settings;

/// <summary>
/// The settings the Sleeper project needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class SleeperSettings
{
    public const string SectionName = "Sleeper";

    /// <summary>
    /// The address every Sleeper API call starts with, ending in a slash.
    /// </summary>
    [Required]
    public Uri? BaseUrl { get; set; }
}
