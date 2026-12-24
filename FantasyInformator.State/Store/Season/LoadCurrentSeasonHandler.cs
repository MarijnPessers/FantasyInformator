using FantasyInformator.Domain.Nfl;
using FantasyInformator.Logic.Services.Nfl;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SeasonState
{
    /// <summary>
    /// The action that loads the current season.
    /// </summary>
    public record LoadCurrentSeasonAction : IAction;

    /// <summary>
    /// Loads the current season into the state, and imports it first when there is none.
    /// </summary>
    public class LoadCurrentSeasonHandler(IStore store, ISeasonLogic seasonLogic)
        : ActionHandler<LoadCurrentSeasonAction>
    {
        private SeasonState SeasonState => store.GetState<SeasonState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadCurrentSeasonAction request, CancellationToken cancellationToken)
        {
            var season = await seasonLogic.GetCurrentSeasonAsync(cancellationToken)
                ?? await ImportCurrentSeasonAsync(cancellationToken);

            if (season is not null)
            {
                SeasonState.Year = season.Year;
                SeasonState.CurrentWeek = season.CurrentWeek;
                SeasonState.LeagueInstances = season.LeagueInstances;
                SeasonState.Games = season.Games;
            }
        }

        /// <summary>
        /// Imports the current season and returns it, or null when that fails.
        /// </summary>
        private async Task<Season?> ImportCurrentSeasonAsync(CancellationToken cancellationToken) =>
            await seasonLogic.ImportSeasonAsync(cancellationToken)
                ? await seasonLogic.GetCurrentSeasonAsync(cancellationToken)
                : null;
    }
}
