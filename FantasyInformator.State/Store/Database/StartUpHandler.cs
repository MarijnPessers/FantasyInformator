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
    /// Wakes the database and, when it answers, checks for unsaved limited-call data and loads the seasons.
    /// </summary>
    public class StartUpHandler(IStore store, ISender<ClientPipeline> sender, IStartupLogic startupLogic)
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
                await LoadAllSeasonsAsync(cancellationToken);
                await LoadCurrentSeasonAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Loads the years of all seasons.
        /// </summary>
        private async Task LoadAllSeasonsAsync(CancellationToken cancellationToken) =>
            await sender.Send(new SeasonState.LoadAllSeasonsAction(), cancellationToken);

        /// <summary>
        /// Loads the current season.
        /// </summary>
        private async Task LoadCurrentSeasonAsync(CancellationToken cancellationToken) =>
            await sender.Send(new SeasonState.LoadCurrentSeasonAction(), cancellationToken);
    }
}
