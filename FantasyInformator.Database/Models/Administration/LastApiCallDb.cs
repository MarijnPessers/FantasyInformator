namespace FantasyInformator.Database.Models.Administration;

/// <summary>
/// The last time an API call was made, one record per caller name and league instance.
/// </summary>
internal class LastApiCallDb
{
    public required string CallerName { get; set; }

    /// <summary>
    /// The external id of the league instance the call was made for; empty when the call isn't made per league instance.
    /// </summary>
    public string LeagueInstanceExternalId { get; set; } = string.Empty;

    public DateTime CalledAtUtc { get; set; }
}
