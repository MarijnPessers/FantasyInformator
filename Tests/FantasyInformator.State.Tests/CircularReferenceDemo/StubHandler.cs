using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.CircularReferenceDemo;

public partial class AState
{
    /// <summary>
    /// The action that <see cref="BState.CallAHandler"/> sends; its handler does nothing.
    /// </summary>
    public record StubAction : IAction;

    /// <summary>
    /// Does nothing, so <see cref="StubAction"/> only needs the lock of <see cref="AState"/>, which <see cref="CallBHandler"/> still holds.
    /// </summary>
    public class StubHandler : ActionHandler<StubAction>
    {
        /// <inheritdoc/>
        public override ValueTask Handle(StubAction request, CancellationToken cancellationToken) =>
            ValueTask.CompletedTask;
    }
}
