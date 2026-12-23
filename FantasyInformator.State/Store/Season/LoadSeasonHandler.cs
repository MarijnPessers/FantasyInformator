using FantasyInformator.Logic.Services.Nfl;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SeasonState
{
    /// <summary>
    /// The action that loads the current season.
    /// </summary>
    public record LoadSeasonAction : IAction;

    /// <summary>
    /// Loads the current season into the state.
    /// </summary>
    public class LoadSeasonHandler(IStore store, ISeasonLogic seasonLogic)
        : ActionHandler<LoadSeasonAction>
    {
        private SeasonState SeasonState => store.GetState<SeasonState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadSeasonAction request, CancellationToken cancellationToken)
        {
            var season = await seasonLogic.GetSeasonAsync(cancellationToken);

            if (season is not null)
            {
                SeasonState.Year = season.Year;
                SeasonState.CurrentWeek = season.CurrentWeek;
                SeasonState.LeagueInstances = season.LeagueInstances;
                SeasonState.Games = season.Games;
            }
        }
    }
}
