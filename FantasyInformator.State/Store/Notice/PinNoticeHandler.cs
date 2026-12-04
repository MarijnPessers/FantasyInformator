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
    /// Adds the notice of each <see cref="PinNoticeAction"/> to the end of <see cref="Notices"/>, and marks the
    /// application as broken when the notice is critical.
    /// </summary>
    public class PinNoticeHandler(IStore store, ISender<ClientPipeline> sender) : ActionHandler<PinNoticeAction>
    {
        private NoticeState NoticeState => store.GetState<NoticeState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(PinNoticeAction request, CancellationToken cancellationToken)
        {
            NoticeState.Notices = NoticeState.Notices.Add(request.Notice);

            if (request.Notice.Severity == NoticeLevel.Critical)
            {
                await sender.Send(new ApplicationState.MarkApplicationBrokenAction(request.Notice), cancellationToken);
            }
        }
    }
}
