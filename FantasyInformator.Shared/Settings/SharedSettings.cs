using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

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

    /// <summary>
    /// The folder where limited-call data is written as a JSON file before each save, and stays when the save fails.
    /// </summary>
    public string LimitedCallDataFolder { get; set; } = string.Empty;

    /// <summary>
    /// The calls that may only be made once per timespan, such as the players call.
    /// </summary>
    [ValidateEnumeratedItems]
    public List<LimitedCallSettings> LimitedCalls { get; } = [];
}
