using FantasyInformator.Domain.Lineups;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Domain.FantasyTeams;

/// <summary>
/// A player on the roster of a fantasy team, with the slot the player is in.
/// </summary>
public class RosteredPlayer : BaseEntity
{
    public Guid FantasyTeamId { get; set; }

    public FantasyTeam? FantasyTeam { get; set; }

    public Guid PlayerId { get; set; }

    public Player? Player { get; set; }

    public Guid SlotId { get; set; }

    public Slot? Slot { get; set; }
}
