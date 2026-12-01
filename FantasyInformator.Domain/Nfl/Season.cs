using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Domain.Nfl;

/// <summary>
/// An NFL season, with its games and the league instances played in it.
/// </summary>
public class Season : BaseEntity
{
    /// <summary>
    /// The year the season starts in.
    /// </summary>
    public int Year { get; set; }

    public int? CurrentWeek { get; set; }

    public List<LeagueInstance>? LeagueInstances { get; init; }

    public List<Game>? Games { get; init; }
}
