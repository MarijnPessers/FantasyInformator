using FantasyInformator.Database.Models.Lineups;

namespace FantasyInformator.Database.Models.Players;

/// <summary>
/// A position a player plays, such as QB or LB.
/// </summary>
internal class PositionDb : BaseEntityDb
{
    public required string Name { get; set; }

    public required string Abbreviation { get; set; }

    /// <summary>
    /// True when a player with this position counts only as their dominant positions, such as DL or DE.
    /// </summary>
    public bool IsDominant { get; set; }

    public List<PlayerPositionDb>? PlayerPositions { get; init; }

    public List<SlotEligibilityDb>? SlotEligibilities { get; init; }
}
