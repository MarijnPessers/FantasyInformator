namespace FantasyInformator.Domain.Administration;

/// <summary>
/// The last time an API call was made, one per call and league instance, so a call an API allows only once a day can be
/// locked until it's allowed again.
/// </summary>
public class LastApiCall
{
    public required string CallerName { get; set; }

    /// <summary>
    /// The external id of the league instance the call was made for; empty when the call isn't made per league instance.
    /// </summary>
    public string LeagueInstanceExternalId { get; set; } = string.Empty;

    public DateTime CalledAtUtc { get; set; }
}
