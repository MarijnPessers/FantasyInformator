using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.State.Abstractions;
using TimeWarp.Mediator;

namespace FantasyInformator.State.Store;

public partial class SeasonState
{
    /// <summary>
    /// The action that imports the season.
    /// </summary>
    public record ImportSeasonAction : ISpinnerAction;

    /// <summary>
    /// Imports the season and saves it, and leaves the state as it is.
    /// </summary>
    public class ImportSeasonHandler(ISeasonLogic seasonLogic) : ActionHandler<ImportSeasonAction>
    {
        /// <inheritdoc/>
        public override async ValueTask Handle(ImportSeasonAction request, CancellationToken cancellationToken) =>
            _ = await seasonLogic.ImportSeasonAsync(cancellationToken);
    }
}
