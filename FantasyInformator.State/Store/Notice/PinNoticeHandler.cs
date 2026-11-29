using FantasyInformator.Shared.Notices;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

public partial class NoticeState
{
    /// <summary>
    /// The action that adds a notice to <see cref="Notices"/>.
    /// </summary>
    public record PinNoticeAction(Notice Notice) : IAction;

    /// <summary>
    /// Adds the notice of each <see cref="PinNoticeAction"/> to the end of <see cref="Notices"/>.
    /// </summary>
    public class PinNoticeHandler(IStore store) : ActionHandler<PinNoticeAction>
    {
        private NoticeState NoticeState => store.GetState<NoticeState>();

        /// <inheritdoc/>
        public override ValueTask Handle(PinNoticeAction request, CancellationToken cancellationToken)
        {
            NoticeState.Notices = NoticeState.Notices.Add(request.Notice);

            return ValueTask.CompletedTask;
        }
    }
}
