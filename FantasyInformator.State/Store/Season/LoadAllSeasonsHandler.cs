using FantasyInformator.Domain.Nfl;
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
    /// Loads the years of all seasons into the state, and imports the season first when there are none.
    /// </summary>
    public class LoadAllSeasonsHandler(IStore store, ISeasonLogic seasonLogic)
        : ActionHandler<LoadAllSeasonsAction>
    {
        private SeasonState SeasonState => store.GetState<SeasonState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadAllSeasonsAction request, CancellationToken cancellationToken)
        {
            var seasons = await GetSeasonsAsync(cancellationToken);

            // On null, the years already held stay.
            if (seasons is not null)
            {
                var currentSeason = FindSeasonWithBiggestYear(seasons);

                SeasonState.AllSeasons = [.. seasons.Select(season => season.Year)];
                SeasonState.Year = currentSeason?.Year;
                SeasonState.CurrentWeek = currentSeason?.CurrentWeek;
            }
        }

        /// <summary>
        /// Returns all seasons, and imports the season first when there are none.
        /// </summary>
        private async Task<List<Season>?> GetSeasonsAsync(CancellationToken cancellationToken)
        {
            var seasons = await seasonLogic.GetAllSeasonsAsync(cancellationToken);

            return seasons is [] ? await ImportSeasonsAsync(cancellationToken) : seasons;
        }

        /// <summary>
        /// Imports the season and returns all seasons, or null when that fails.
        /// </summary>
        private async Task<List<Season>?> ImportSeasonsAsync(CancellationToken cancellationToken) =>
            await seasonLogic.ImportSeasonAsync(cancellationToken)
                ? await seasonLogic.GetAllSeasonsAsync(cancellationToken)
                : null;

        /// <summary>
        /// Returns the season with the biggest year, or null when there are no seasons.
        /// </summary>
        private static Season? FindSeasonWithBiggestYear(List<Season> seasons) =>
            seasons.MaxBy(season => season.Year);
    }
}
