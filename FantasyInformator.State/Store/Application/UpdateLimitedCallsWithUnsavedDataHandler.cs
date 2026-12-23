using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that replaces <see cref="LimitedCallsWithUnsavedData"/> with the limited calls whose data is
    /// received but not yet saved.
    /// </summary>
    /// <param name="ReceivedTimes">The UTC time at which the data was received, per caller name; null when it isn't
    /// known.</param>
    public record UpdateLimitedCallsWithUnsavedDataAction(IReadOnlyDictionary<string, DateTime?> ReceivedTimes)
        : IAction;

    /// <summary>
    /// Replaces <see cref="LimitedCallsWithUnsavedData"/> with one <see cref="UnsavedLimitedCall"/> per caller name
    /// in the action.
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
            ApplicationState.LimitedCallsWithUnsavedData =
            [
                .. request.ReceivedTimes.Select(receivedTime => new UnsavedLimitedCall
                {
                    CallerName = receivedTime.Key,
                    ReceivedAtUtc = receivedTime.Value,
                }),
            ];

            return ValueTask.CompletedTask;
        }
    }
}
