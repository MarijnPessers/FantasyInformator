using FantasyInformator.Database.Models.Leagues;

namespace FantasyInformator.Database.Models.Lineups;

/// <summary>
/// How many times a league instance has one slot.
/// </summary>
internal class LeagueSlotDb : BaseEntityDb
{
    public Guid LeagueInstanceId { get; set; }

    public LeagueInstanceDb? LeagueInstance { get; set; }

    public Guid SlotId { get; set; }

    public SlotDb? Slot { get; set; }

    public int Count { get; set; }
}
