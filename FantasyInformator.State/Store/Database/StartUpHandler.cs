using FantasyInformator.Logic.Services.Startup;
using FantasyInformator.State.Abstractions;
using FantasyInformator.State.Enums;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class DatabaseState
{
    /// <summary>
    /// The action that starts the application.
    /// </summary>
    public record StartUpAction(string? SpinnerMessage = null) : ISpinnerAction;

    /// <summary>
    /// Starts the application, and sets <see cref="DatabaseWakeUpStatus"/> to Waiting and then to Awake or Unavailable.
    /// </summary>
    public class StartUpHandler(IStore store, IStartupLogic startupLogic)
        : ActionHandler<StartUpAction>
    {
        private DatabaseState DatabaseState => store.GetState<DatabaseState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(StartUpAction request, CancellationToken cancellationToken)
        {
            DatabaseState.DatabaseWakeUpStatus = DatabaseWakeUpStatus.Waiting;

            var isAwake = await startupLogic.WakeUpDatabaseAsync(cancellationToken);

            DatabaseState.DatabaseWakeUpStatus = isAwake ? DatabaseWakeUpStatus.Awake : DatabaseWakeUpStatus.Unavailable;

            if (isAwake)
            {
                await startupLogic.CheckForUnsavedLimitedCallDataAsync(cancellationToken);
            }
        }
    }
}
