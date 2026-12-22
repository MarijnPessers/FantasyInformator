using FantasyInformator.Database.Models.FantasyTeams;

namespace FantasyInformator.Database.Models.Lineups;

/// <summary>
/// A place in a lineup that a player can fill, such as QB, Flex or Bench.
/// </summary>
internal class SlotDb : BaseEntityDb
{
    /// <summary>
    /// The external id of the slot.
    /// </summary>
    public required string ExternalId { get; set; }

    public required string Name { get; set; }

    public required string Abbreviation { get; set; }

    public List<LeagueSlotDb>? LeagueSlots { get; init; }

    public List<SlotEligibilityDb>? SlotEligibilities { get; init; }

    public List<RosteredPlayerDb>? RosteredPlayers { get; init; }
}
