using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Domain.FantasyTeams;

/// <summary>
/// A fantasy team in one league instance, with its owner and its rostered players.
/// </summary>
public class FantasyTeam : BaseEntity
{
    public required string ExternalId { get; set; }

    public Guid? OwnerId { get; set; }

    public Owner? Owner { get; set; }

    public Guid LeagueInstanceId { get; set; }

    public LeagueInstance? LeagueInstance { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<RosteredPlayer>? RosteredPlayers { get; init; }
}
