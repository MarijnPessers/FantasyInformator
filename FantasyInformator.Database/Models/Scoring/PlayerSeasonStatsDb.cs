using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Players;

namespace FantasyInformator.Database.Models.Scoring;

/// <summary>
/// The fantasy scores of a player in a league instance, added up to the latest game played.
/// </summary>
internal class PlayerSeasonStatsDb : BaseEntityDb
{
    public Guid PlayerId { get; set; }

    public PlayerDb? Player { get; set; }

    public Guid LeagueInstanceId { get; set; }

    public LeagueInstanceDb? LeagueInstance { get; set; }

    public decimal? TotalScore { get; set; }

    public int GamesActive { get; set; }

    /// <summary>
    /// The average over all active games.
    /// </summary>
    public decimal? AverageScore { get; set; }

    /// <summary>
    /// The average over the last 3 active games.
    /// </summary>
    public decimal? AverageScoreLast3 { get; set; }

    /// <summary>
    /// The median over all active games.
    /// </summary>
    public decimal? MedianScore { get; set; }
}
