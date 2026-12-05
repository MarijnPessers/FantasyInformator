using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Notices;
using FantasyInformator.State.Store;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Tests.Notices;

/// <summary>
/// Tests <see cref="NoticeBoard"/>.
/// </summary>
[TestClass]
public class NoticeBoardTests
{
    private ISender<ClientPipeline> _sender = null!;
    private NoticeBoard _noticeBoard = null!;

    /// <summary>
    /// Makes the notice board with a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _noticeBoard = new NoticeBoard(_sender);
    }

    /// <summary>
    /// Checks that pinning a notice sends one <see cref="NoticeState.PinNoticeAction"/> with that notice.
    /// </summary>
    [TestMethod]
    public async Task Pin_ShouldSendThePinActionWithTheNotice_WhenCalledAsync()
    {
        var notice = new Notice(NoticeLevel.Error, "Database", "The database isn't available.", true, null);

        _noticeBoard.Pin(notice);

        await _sender.Received(1).Send(
            Arg.Is<NoticeState.PinNoticeAction>(action => action.Notice == notice),
            Arg.Any<CancellationToken>());
    }
}
