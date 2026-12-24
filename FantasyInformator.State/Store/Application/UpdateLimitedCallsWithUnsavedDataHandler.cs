using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that puts one limited call in <see cref="LimitedCallsWithUnsavedData"/>, or removes it once its data
    /// is saved.
    /// </summary>
    /// <param name="CallerName">The caller name of the limited call.</param>
    /// <param name="ReceivedAtUtc">The UTC time at which the data was received, or null when it isn't known.</param>
    /// <param name="IsSaved">Whether the data is saved, so the limited call is removed.</param>
    public record UpdateLimitedCallsWithUnsavedDataAction(string CallerName, DateTime? ReceivedAtUtc, bool IsSaved)
        : IAction;

    /// <summary>
    /// Puts one limited call in <see cref="LimitedCallsWithUnsavedData"/>, or removes it once its data is saved.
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
            var otherLimitedCalls = ApplicationState.LimitedCallsWithUnsavedData
                .RemoveAll(limitedCall => limitedCall.CallerName == request.CallerName);

            ApplicationState.LimitedCallsWithUnsavedData = request.IsSaved
                ? otherLimitedCalls
                : otherLimitedCalls.Add(new UnsavedLimitedCall
                {
                    CallerName = request.CallerName,
                    ReceivedAtUtc = request.ReceivedAtUtc,
                });

            return ValueTask.CompletedTask;
        }
    }
}
