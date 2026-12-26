namespace FantasyInformator.Database.Models.Leagues;

internal class LeagueDb : BaseEntityDb
{
    /// <summary>
    /// The external id of the league instance this league was first saved with.
    /// </summary>
    public required string ExternalId { get; set; }

    public required string Name { get; set; }

    public List<LeagueInstanceDb>? LeagueInstances { get; init; }
}
