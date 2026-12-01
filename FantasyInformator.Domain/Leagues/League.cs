namespace FantasyInformator.Domain.Leagues;

/// <summary>
/// A fantasy league, with its league instances.
/// </summary>
public class League : BaseEntity
{
    public required string Name { get; set; }

    public List<LeagueInstance>? LeagueInstances { get; init; }
}
