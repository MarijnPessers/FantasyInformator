using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SpinnerState
{
    /// <summary>
    /// The action that starts a spinner with <c>SpinnerId</c> and <c>Message</c>.
    /// </summary>
    public record SpinnerStartAction(Guid SpinnerId, string? Message) : IAction;

    /// <summary>
    /// Adds the spinner of a <see cref="SpinnerStartAction"/> to the end of <see cref="ActiveSpinners"/>.
    /// </summary>
    public class SpinnerStartHandler(IStore store) : ActionHandler<SpinnerStartAction>
    {
        private SpinnerState SpinnerState => store.GetState<SpinnerState>();

        /// <inheritdoc/>
        public override ValueTask Handle(SpinnerStartAction request, CancellationToken cancellationToken)
        {
            SpinnerState.ActiveSpinners.Add(new ActiveSpinner(request.SpinnerId, request.Message));

            return ValueTask.CompletedTask;
        }
    }
}
