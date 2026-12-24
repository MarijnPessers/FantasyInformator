using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Nfl;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the current season and the years of all seasons.
/// </summary>
public sealed partial class SeasonState : State<SeasonState>
{
    /// <summary>
    /// The year the season starts in.
    /// </summary>
    public int? Year { get; private set; }

    public int? CurrentWeek { get; private set; }

    [CloneShared]
    public List<LeagueInstance>? LeagueInstances { get; private set; }

    [CloneShared]
    public List<Game>? Games { get; private set; }

    /// <summary>
    /// The years of all seasons.
    /// </summary>
    [CloneShared]
    public List<int> AllSeasons { get; private set; } = [];

    /// <inheritdoc/>
    public override void Initialize()
    {
        Year = null;
        CurrentWeek = null;
        LeagueInstances = null;
        Games = null;
        AllSeasons = [];
    }
}
