using FantasyInformator.Shared.SessionRecords.Notices;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class ApplicationState
{
    /// <summary>
    /// The action that marks the application as broken by a critical notice.
    /// </summary>
    public record MarkApplicationBrokenAction(Notice Notice) : IAction;

    /// <summary>
    /// Sets <see cref="IsBroken"/> to true and keeps the notice in <see cref="BreakingNotice"/>.
    /// </summary>
    public class MarkApplicationBrokenHandler(IStore store) : ActionHandler<MarkApplicationBrokenAction>
    {
        private ApplicationState ApplicationState => store.GetState<ApplicationState>();

        /// <inheritdoc/>
        public override ValueTask Handle(MarkApplicationBrokenAction request, CancellationToken cancellationToken)
        {
            ApplicationState.IsBroken = true;
            ApplicationState.BreakingNotice = request.Notice;

            return ValueTask.CompletedTask;
        }
    }
}
