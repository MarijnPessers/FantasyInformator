using FantasyInformator.Logic.Services.Players;
using FantasyInformator.State.Abstractions;
using TimeWarp.Mediator;

namespace FantasyInformator.State.Store;

public partial class PlayerState
{
    /// <summary>
    /// The action that imports all players from Sleeper.
    /// </summary>
    public record ImportAllPlayersAction : ISpinnerAction;

    /// <summary>
    /// Imports all players and saves them, and leaves the state as it is.
    /// </summary>
    public class ImportAllPlayersHandler(IPlayerLogic playerLogic) : ActionHandler<ImportAllPlayersAction>
    {
        /// <inheritdoc/>
        public override async ValueTask Handle(ImportAllPlayersAction request, CancellationToken cancellationToken) =>
            _ = await playerLogic.ImportAllPlayersAsync(cancellationToken);
    }
}
