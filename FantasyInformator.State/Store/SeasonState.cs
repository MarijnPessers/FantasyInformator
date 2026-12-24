using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Nfl;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the picked year, the current week and the years of all seasons.
/// </summary>
public sealed partial class SeasonState : State<SeasonState>
{
    private const int LastWeek = 18;

    /// <summary>
    /// The picked year, by default the biggest year.
    /// </summary>
    public int? Year { get; private set; }

    /// <summary>
    /// The current week of the biggest year, also when another year is picked.
    /// </summary>
    public int? CurrentWeek { get; private set; }

    /// <summary>
    /// The current week when the biggest year is picked, else the last week.
    /// </summary>
    public int? CurrentWeekOfYear => IsBiggestYear ? CurrentWeek : LastWeek;

    [CloneShared]
    public List<LeagueInstance>? LeagueInstances { get; private set; }

    [CloneShared]
    public List<Game>? Games { get; private set; }

    /// <summary>
    /// The years of all seasons.
    /// </summary>
    [CloneShared]
    public List<int> AllSeasons { get; private set; } = [];

    private bool IsBiggestYear => AllSeasons.TrueForAll(year => year <= Year);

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
