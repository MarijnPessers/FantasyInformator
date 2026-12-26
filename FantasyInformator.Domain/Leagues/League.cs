namespace FantasyInformator.Domain.Leagues;

/// <summary>
/// A fantasy league, with its league instances.
/// </summary>
public class League : BaseEntity
{
    /// <summary>
    /// The external id of the league instance this league was first saved with.
    /// </summary>
    public required string ExternalId { get; set; }

    public required string Name { get; set; }

    public List<LeagueInstance>? LeagueInstances { get; init; }
}
