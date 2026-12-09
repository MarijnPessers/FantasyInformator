using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that replaces <see cref="LimitedCallsWithUnsavedData"/> with the call names whose data is fetched but
    /// not yet saved.
    /// </summary>
    /// <param name="CallNames">The call names of all limited calls with unsaved data.</param>
    public record UpdateLimitedCallsWithUnsavedDataAction(IReadOnlyCollection<string> CallNames) : IAction;

    /// <summary>
    /// Replaces <see cref="LimitedCallsWithUnsavedData"/> with the call names in the action.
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
            ApplicationState.LimitedCallsWithUnsavedData = [.. request.CallNames];

            return ValueTask.CompletedTask;
        }
    }
}
