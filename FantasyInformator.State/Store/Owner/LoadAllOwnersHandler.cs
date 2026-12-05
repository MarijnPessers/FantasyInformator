using FantasyInformator.Logic.Services.FantasyTeams;
using FantasyInformator.Shared.Settings;
using FantasyInformator.State.Abstractions;
using Microsoft.Extensions.Options;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class OwnerState
{
    /// <summary>
    /// The action that loads all owners from the database.
    /// </summary>
    public record LoadAllOwnersAction : ISpinnerAction;

    // Unused: kept as an example.
    /// <summary>
    /// Loads all owners into <see cref="Owners"/>, and sets <see cref="FocusOwner"/> to the owner whose name is
    /// <see cref="SharedSettings.SleeperUsername"/>.
    /// </summary>
    public class LoadAllOwnersHandler(IStore store, IOwnerLogic ownerLogic, IOptions<SharedSettings> settings)
        : ActionHandler<LoadAllOwnersAction>
    {
        private OwnerState OwnerState => store.GetState<OwnerState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(LoadAllOwnersAction request, CancellationToken cancellationToken)
        {
            var owners = await ownerLogic.LoadAllOwnersAsync(cancellationToken);

            // On null, the owners already held stay.
            if (owners is not null)
            {
                OwnerState.Owners = owners;
                OwnerState.FocusOwner = owners.Find(owner => owner.Name == settings.Value.SleeperUsername);
            }
        }
    }
}
