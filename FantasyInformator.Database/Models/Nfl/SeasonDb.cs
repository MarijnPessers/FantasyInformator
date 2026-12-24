using FantasyInformator.Database.Models.Leagues;

namespace FantasyInformator.Database.Models.Nfl;

internal class SeasonDb : BaseEntityDb
{
    /// <summary>
    /// The year the season starts in.
    /// </summary>
    public int Year { get; set; }

    public int? CurrentWeek { get; set; }

    public List<LeagueInstanceDb>? LeagueInstances { get; init; }

    public List<GameDb>? Games { get; init; }
}
