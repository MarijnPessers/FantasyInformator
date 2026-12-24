using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using NSubstitute;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="CopyButton"/>.
/// </summary>
[TestClass]
public class CopyButtonTests
{
    private const string CopyFunction = "navigator.clipboard.writeText";
    private const string CopiedText = "TestText";

    private BunitContext _context = null!;
    private INoticeBoard _noticeBoard = null!;

    /// <summary>
    /// Makes the context that renders the component, with a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _noticeBoard = Substitute.For<INoticeBoard>();
        _context = new BunitContext();
        _ = _context.Services.AddSingleton(_noticeBoard);
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that a click puts the text on the clipboard.
    /// </summary>
    [TestMethod]
    public async Task CopyAsync_ShouldPutTextOnClipboard_WhenClickedAsync()
    {
        _ = _context.JSInterop.SetupVoid(CopyFunction, CopiedText).SetVoidResult();
        var component = _context.Render<CopyButton>(x => x.Add(y => y.Text, CopiedText));

        await component.Find("button").ClickAsync(new MouseEventArgs());

        var invocation = _context.JSInterop.VerifyInvoke(CopyFunction);
        Assert.AreEqual(CopiedText, invocation.Arguments[0]);
        _noticeBoard.DidNotReceive().Pin(Arg.Any<Notice>());
    }

    /// <summary>
    /// Checks that a warning for the user is pinned when copying fails.
    /// </summary>
    [TestMethod]
    public async Task CopyAsync_ShouldPinWarning_WhenCopyingFailsAsync()
    {
        var exception = new JSException("TestException");
        _ = _context.JSInterop.SetupVoid(CopyFunction, CopiedText).SetException(exception);
        var component = _context.Render<CopyButton>(x => x.Add(y => y.Text, CopiedText));

        await component.Find("button").ClickAsync(new MouseEventArgs());

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Warning && notice.ShowToUser && notice.Exception == exception));
    }
}
