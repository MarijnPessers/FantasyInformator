using System.ComponentModel.DataAnnotations;

namespace FantasyInformator.Service.Nflverse.Settings;

/// <summary>
/// The settings this project needs.
/// </summary>
public class NflverseSettings
{
    public const string SectionName = "Nflverse";

    /// <summary>
    /// The address every call starts with, ending in a slash.
    /// </summary>
    [Required]
    public Uri? BaseUrl { get; set; }
}
