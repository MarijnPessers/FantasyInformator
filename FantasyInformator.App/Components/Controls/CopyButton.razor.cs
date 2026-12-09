using FantasyInformator.App.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FantasyInformator.App.Components.Controls;

/// <summary>
/// A button with the copy icon that puts <see cref="Text"/> on the clipboard, and pins a warning when that fails.
/// </summary>
public sealed partial class CopyButton(IJSRuntime jsRuntime, INoticeBoard noticeBoard)
{
    /// <summary>
    /// The text that goes on the clipboard.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public string Text { get; set; } = string.Empty;

    private async Task CopyAsync()
    {
        try
        {
            await jsRuntime.InvokeVoidAsync("navigator.clipboard.writeText", CancellationToken.None, Text);
        }
        catch (JSException exception)
        {
            noticeBoard.Pin(new Notice(
                NoticeLevel.Warning,
                Texts.CopyFailedHeader,
                Texts.CopyFailedMessage,
                ShowToUser: true,
                exception));
        }
    }
}
