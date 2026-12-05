using FantasyInformator.Domain.Administration;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that replaces <see cref="LastApiCalls"/> with the last-call time of each call name.
    /// </summary>
    /// <param name="LastCallTimes">The UTC time of the last call, per call name.</param>
    public record UpdateLastApiCallsAction(IReadOnlyDictionary<string, DateTime> LastCallTimes) : IAction;

    /// <summary>
    /// Replaces <see cref="LastApiCalls"/> with one <see cref="LastApiCall"/> per call name in the action.
    /// </summary>
    public class UpdateLastApiCallsHandler(IStore store) : ActionHandler<UpdateLastApiCallsAction>
    {
        private ApplicationState ApplicationState => store.GetState<ApplicationState>();

        /// <inheritdoc/>
        public override ValueTask Handle(UpdateLastApiCallsAction request, CancellationToken cancellationToken)
        {
            ApplicationState.LastApiCalls =
            [
                .. request.LastCallTimes.Select(lastCallTime => new LastApiCall
                {
                    CallName = lastCallTime.Key,
                    CalledAtUtc = lastCallTime.Value,
                }),
            ];

            return ValueTask.CompletedTask;
        }
    }
}
