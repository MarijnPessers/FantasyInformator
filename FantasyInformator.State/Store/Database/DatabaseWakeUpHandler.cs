using FantasyInformator.Logic.Services.Databases;
using FantasyInformator.State.Abstractions;
using FantasyInformator.State.Enums;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class DatabaseState
{
    /// <summary>
    /// The action that wakes the database.
    /// </summary>
    public record DatabaseWakeUpAction(string? SpinnerMessage = null) : ISpinnerAction;

    /// <summary>
    /// Wakes the database, and sets <see cref="DatabaseWakeUpStatus"/> to Waiting and then to Awake or Unavailable.
    /// </summary>
    public class DatabaseWakeUpHandler(IStore store, IDatabaseWakeUpLogic databaseWakeUpLogic)
        : ActionHandler<DatabaseWakeUpAction>
    {
        private DatabaseState DatabaseState => store.GetState<DatabaseState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(DatabaseWakeUpAction request, CancellationToken cancellationToken)
        {
            DatabaseState.DatabaseWakeUpStatus = DatabaseWakeUpStatus.Waiting;

            var isAwake = await databaseWakeUpLogic.WakeUpAsync(cancellationToken);

            DatabaseState.DatabaseWakeUpStatus = isAwake ? DatabaseWakeUpStatus.Awake : DatabaseWakeUpStatus.Unavailable;
        }
    }
}
