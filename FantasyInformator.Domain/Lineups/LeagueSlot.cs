using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Domain.Lineups;

/// <summary>
/// How many times a league instance has one slot.
/// </summary>
public class LeagueSlot : BaseEntity
{
    public Guid LeagueInstanceId { get; set; }

    public LeagueInstance? LeagueInstance { get; set; }

    public Guid SlotId { get; set; }

    public Slot? Slot { get; set; }

    public int Count { get; set; }
}
