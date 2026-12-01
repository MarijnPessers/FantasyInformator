using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SpinnerState
{
    /// <summary>
    /// The action that ends the spinner with <c>SpinnerId</c>.
    /// </summary>
    public record SpinnerEndAction(Guid SpinnerId) : IAction;

    /// <summary>
    /// Removes the spinner of a <see cref="SpinnerEndAction"/> from <see cref="ActiveSpinners"/>.
    /// </summary>
    public class SpinnerEndHandler(IStore store) : ActionHandler<SpinnerEndAction>
    {
        private SpinnerState SpinnerState => store.GetState<SpinnerState>();

        /// <inheritdoc/>
        public override ValueTask Handle(SpinnerEndAction request, CancellationToken cancellationToken)
        {
            _ = SpinnerState.ActiveSpinners.RemoveAll(activeSpinner => activeSpinner.SpinnerId == request.SpinnerId);

            return ValueTask.CompletedTask;
        }
    }
}
