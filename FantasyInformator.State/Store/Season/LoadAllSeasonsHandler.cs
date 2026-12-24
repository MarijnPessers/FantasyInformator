using FantasyInformator.Logic.Services.Nfl;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SeasonState
{
    /// <summary>
    /// The action that loads the years of all seasons.
    /// </summary>
    public record LoadAllSeasonsAction : IAction;

    /// <summary>
    /// Loads the years of all seasons into the state.
    /// </summary>
    public class LoadAllSeasonsHandler(IStore store, ISeasonLogic seasonLogic)
        : ActionHandler<LoadAllSeasonsAction>
    {
        private SeasonState SeasonState => store.GetState<SeasonState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadAllSeasonsAction request, CancellationToken cancellationToken)
        {
            var allSeasons = await seasonLogic.GetAllSeasonsAsync(cancellationToken);

            // On null, the years already held stay.
            if (allSeasons is not null)
            {
                SeasonState.AllSeasons = [.. allSeasons.Select(season => season.Year)];
            }
        }
    }
}
