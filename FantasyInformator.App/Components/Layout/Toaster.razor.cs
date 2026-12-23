using FantasyInformator.App.Components.Styling;
using FantasyInformator.App.Settings;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Store;
using Microsoft.Extensions.Options;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// Shows each new notice for the user as a toast, until the toast duration of the settings has passed.
/// </summary>
public sealed partial class Toaster(IOptions<AppSettings> settings) : TimeWarpStateComponent
{
    private readonly List<Toast> _toasts = [];

    private int _handledNoticeCount;

    private IReadOnlyList<Toast> Toasts => _toasts;

    private NoticeState NoticeState => GetState<NoticeState>();

    /// <inheritdoc/>
    public override bool ShouldReRender(Type stateType)
    {
        _ = InvokeAsync(ShowNewNotices);

        return base.ShouldReRender(stateType);
    }

    protected override void OnInitialized() =>
        ShowNewNotices();

    private void RemoveToast(Toast toast) =>
        _ = _toasts.Remove(toast);

    private void ShowNewNotices()
    {
        var notices = NoticeState.Notices;

        foreach (var notice in notices.Skip(_handledNoticeCount).Where(IsShownToUser))
        {
            var toast = new Toast(notice, notice.Severity.ToToastBarColorClass());
            _toasts.Add(toast);
            _ = RemoveAfterToastDurationAsync(toast);
        }

        _handledNoticeCount = notices.Count;
    }

    private bool IsShownToUser(Notice notice) =>
        notice.ShowToUser || notice.Severity >= settings.Value.DisplayLevel;

    private async Task RemoveAfterToastDurationAsync(Toast toast)
    {
        var cancellationToken = CancellationToken;

        await Task.Delay(settings.Value.ToastDuration, cancellationToken)
            .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        await InvokeAsync(() =>
        {
            _ = _toasts.Remove(toast);
            StateHasChanged();
        });
    }

    private sealed class Toast(Notice notice, string barColorClass)
    {
        public string Header => notice.Header;

        public string Message => notice.Message;

        public string BarColorClass => barColorClass;
    }
}
