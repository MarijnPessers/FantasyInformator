using FantasyInformator.Domain.Lineups;

namespace FantasyInformator.Domain.Players;

/// <summary>
/// A position a player plays, such as QB or LB.
/// </summary>
public class Position : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public required string Abbreviation { get; set; }

    /// <summary>
    /// True when a player with this position counts only as their dominant positions, such as DL or DE.
    /// </summary>
    public bool IsDominant { get; set; }

    public List<PlayerPosition>? PlayerPositions { get; init; }

    public List<SlotEligibility>? SlotEligibilities { get; init; }
}
