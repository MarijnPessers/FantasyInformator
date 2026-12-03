using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.CircularReferenceDemo;

public partial class AState
{
    /// <summary>
    /// The action that starts the chain; its handler calls <see cref="BState.CallAAction"/>.
    /// </summary>
    public record CallBAction : IAction;

    /// <summary>
    /// Sends <see cref="BState.CallAAction"/> and waits for it, while <see cref="AState"/> is locked.
    /// </summary>
    public class CallBHandler(ISender<ClientPipeline> sender) : ActionHandler<CallBAction>
    {
        /// <inheritdoc/>
        public override async ValueTask Handle(CallBAction request, CancellationToken cancellationToken) =>
            await sender.Send(new BState.CallAAction(), cancellationToken);
    }
}
