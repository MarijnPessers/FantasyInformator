using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.CircularReferenceDemo;

public partial class BState
{
    /// <summary>
    /// The action that <see cref="AState.CallBHandler"/> sends; its handler calls <see cref="AState.StubAction"/>.
    /// </summary>
    public record CallAAction : IAction;

    /// <summary>
    /// Sends <see cref="AState.StubAction"/> and waits for it, while <see cref="BState"/> is locked.
    /// </summary>
    public class CallAHandler(ISender<ClientPipeline> sender) : ActionHandler<CallAAction>
    {
        /// <inheritdoc/>
        public override async ValueTask Handle(CallAAction request, CancellationToken cancellationToken) =>
            await sender.Send(new AState.StubAction(), cancellationToken);
    }
}
