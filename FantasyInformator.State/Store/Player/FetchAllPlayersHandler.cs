using FantasyInformator.Logic.Services.Players;
using FantasyInformator.State.Abstractions;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class PlayerState
{
    /// <summary>
    /// The action that fetches all players from Sleeper.
    /// </summary>
    public record FetchAllPlayersAction : ISpinnerAction;

    /// <summary>
    /// Fetches all players and saves them, and leaves the state as it is.
    /// </summary>
    public class FetchAllPlayersHandler(IPlayerLogic playerLogic) : ActionHandler<FetchAllPlayersAction>
    {
        /// <inheritdoc/>
        public override async ValueTask Handle(FetchAllPlayersAction request, CancellationToken cancellationToken) =>
            _ = await playerLogic.FetchAllPlayersAsync(cancellationToken);
    }
}
