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
    /// Fetches all players and puts them in the state in place of the players it held.
    /// </summary>
    public class FetchAllPlayersHandler(IStore store, IPlayerLogic playerLogic) : ActionHandler<FetchAllPlayersAction>
    {
        private PlayerState PlayerState => store.GetState<PlayerState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(FetchAllPlayersAction request, CancellationToken cancellationToken)
        {
            var players = await playerLogic.FetchAllPlayersAsync(cancellationToken);

            // On null, the players already held stay.
            if (players is not null)
            {
                PlayerState.ReplacePlayers(players);
            }
        }
    }
}
