using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Models.FantasyTeams;

/// <summary>
/// A player on the roster of a fantasy team, with the slot the player is in.
/// </summary>
internal class RosteredPlayerDb : BaseEntityDb
{
    public Guid FantasyTeamId { get; set; }

    public FantasyTeamDb? FantasyTeam { get; set; }

    public Guid PlayerId { get; set; }

    public PlayerDb? Player { get; set; }

    public Guid SlotId { get; set; }

    public SlotDb? Slot { get; set; }
}
