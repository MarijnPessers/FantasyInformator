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

    /// <summary>
    /// The timespan in which the call may only be made once.
    /// </summary>
    [Range(typeof(TimeSpan), "00:00:01", "10675199.02:48:05", ParseLimitsInInvariantCulture = true)]
    public TimeSpan Timespan { get; set; }
}
