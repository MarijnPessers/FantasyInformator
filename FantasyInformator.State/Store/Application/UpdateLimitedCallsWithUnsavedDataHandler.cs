using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that replaces <see cref="LimitedCallsWithUnsavedData"/> with the caller names whose data is fetched but
    /// not yet saved.
    /// </summary>
    /// <param name="CallerNames">The caller names of all limited calls with unsaved data.</param>
    public record UpdateLimitedCallsWithUnsavedDataAction(IReadOnlyCollection<string> CallerNames) : IAction;

    /// <summary>
    /// Replaces <see cref="LimitedCallsWithUnsavedData"/> with the caller names in the action.
    /// </summary>
    public class UpdateLimitedCallsWithUnsavedDataHandler(IStore store)
        : ActionHandler<UpdateLimitedCallsWithUnsavedDataAction>
    {
        private ApplicationState ApplicationState => store.GetState<ApplicationState>();

        /// <inheritdoc/>
        public override ValueTask Handle(
            UpdateLimitedCallsWithUnsavedDataAction request,
            CancellationToken cancellationToken)
        {
            ApplicationState.LimitedCallsWithUnsavedData = [.. request.CallerNames];

            return ValueTask.CompletedTask;
        }
    }
}
