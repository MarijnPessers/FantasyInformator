using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class SeasonState
{
    /// <summary>
    /// The action that changes the picked year.
    /// </summary>
    public record ChangeYearAction(int Year) : IAction;

    /// <summary>
    /// Changes the picked year.
    /// </summary>
    public class ChangeYearHandler(IStore store) : ActionHandler<ChangeYearAction>
    {
        private SeasonState SeasonState => store.GetState<SeasonState>();

        /// <inheritdoc/>
        public override ValueTask Handle(ChangeYearAction request, CancellationToken cancellationToken)
        {
            SeasonState.Year = request.Year;

            return ValueTask.CompletedTask;
        }
    }
}
