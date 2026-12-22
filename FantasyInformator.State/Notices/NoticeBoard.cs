using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Notices;

/// <summary>
/// Pins a notice by sending <see cref="NoticeState.PinNoticeAction"/>, without waiting for it.
/// </summary>
public class NoticeBoard(ISender<ClientPipeline> sender) : INoticeBoard
{
    /// <inheritdoc/>
    public void Pin(Notice notice) =>
        _ = sender.Send(new NoticeState.PinNoticeAction(notice), CancellationToken.None).AsTask();
}
