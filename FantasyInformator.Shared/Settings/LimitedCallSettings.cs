using System.ComponentModel.DataAnnotations;

namespace FantasyInformator.Shared.Settings;

/// <summary>
/// The settings of one limited call, which may only be made once per timespan.
/// </summary>
public class LimitedCallSettings
{
    /// <summary>
    /// The full name of the service method: the full name of its class, a dot and its method name.
    /// </summary>
    [Required]
    public string CallName { get; set; } = string.Empty;
}
