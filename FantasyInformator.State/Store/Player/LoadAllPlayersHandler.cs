using FantasyInformator.Logic.Services.Players;
using FantasyInformator.State.Abstractions;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class PlayerState
{
    /// <summary>
    /// The action that loads all players from the database.
    /// </summary>
    /// <param name="Force">When true, the players are loaded even when the state already holds players.</param>
    public record LoadAllPlayersAction(bool Force = false) : ISpinnerAction;

    // Unused: kept as an example.
    /// <summary>
    /// Loads all players into the state in place of the players it held, unless it holds players and the action
    /// isn't forced.
    /// </summary>
    public class LoadAllPlayersHandler(IStore store, IPlayerLogic playerLogic) : ActionHandler<LoadAllPlayersAction>
    {
        private PlayerState PlayerState => store.GetState<PlayerState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadAllPlayersAction request, CancellationToken cancellationToken)
        {
            if (!request.Force && PlayerState.Players.Count > 0)
            {
                return;
            }

            var players = await playerLogic.LoadAllPlayersAsync(cancellationToken);

            // On null, the players already held stay.
            if (players is not null)
            {
                PlayerState.ReplacePlayers(players);
            }
        }
    }
}
