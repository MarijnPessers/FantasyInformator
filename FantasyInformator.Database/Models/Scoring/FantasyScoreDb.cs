using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Models.Scoring;

/// <summary>
/// The fantasy points a player scored in a game for a league instance.
/// </summary>
internal class FantasyScoreDb : BaseEntityDb
{
    public Guid GameAppearanceId { get; set; }

    public GameAppearanceDb? GameAppearance { get; set; }

    public Guid LeagueInstanceId { get; set; }

    public LeagueInstanceDb? LeagueInstance { get; set; }

    public decimal? Points { get; set; }
}
