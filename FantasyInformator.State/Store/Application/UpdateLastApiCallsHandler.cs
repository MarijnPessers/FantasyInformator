using FantasyInformator.Domain.Administration;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that puts one last API call in <see cref="LastApiCalls"/>.
    /// </summary>
    public record UpdateLastApiCallsAction(LastApiCall LastApiCall) : IAction;

    /// <summary>
    /// Puts the last API call in <see cref="LastApiCalls"/>, in place of the one with the same caller name and league
    /// instance.
    /// </summary>
    public class UpdateLastApiCallsHandler(IStore store) : ActionHandler<UpdateLastApiCallsAction>
    {
        private ApplicationState ApplicationState => store.GetState<ApplicationState>();

        /// <inheritdoc/>
        public override ValueTask Handle(UpdateLastApiCallsAction request, CancellationToken cancellationToken)
        {
            ApplicationState.LastApiCalls = ApplicationState.LastApiCalls
                .RemoveAll(lastApiCall =>
                    lastApiCall.CallerName == request.LastApiCall.CallerName
                    && lastApiCall.LeagueInstanceExternalId == request.LastApiCall.LeagueInstanceExternalId)
                .Add(request.LastApiCall);

            return ValueTask.CompletedTask;
        }
    }
}
