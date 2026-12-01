namespace FantasyInformator.Domain.FantasyTeams;

/// <summary>
/// The owner of fantasy teams.
/// </summary>
public class Owner : BaseEntity
{
    public required string ExternalId { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<FantasyTeam>? FantasyTeams { get; init; }
}
