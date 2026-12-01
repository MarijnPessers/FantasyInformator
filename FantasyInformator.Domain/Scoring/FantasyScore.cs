using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Domain.Scoring;

/// <summary>
/// The fantasy points a player scored in a game for a league instance.
/// </summary>
public class FantasyScore : BaseEntity
{
    public Guid GameAppearanceId { get; set; }

    public GameAppearance? GameAppearance { get; set; }

    public Guid LeagueInstanceId { get; set; }

    public LeagueInstance? LeagueInstance { get; set; }

    public decimal? Points { get; set; }
}
