using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Components.Styling;

/// <summary>
/// Turns a <see cref="NoticeLevel"/> into a Tailwind class.
/// </summary>
public static class NoticeLevelExtensions
{
    extension(NoticeLevel noticeLevel)
    {
        /// <summary>
        /// Returns the Tailwind class for the color of the bar at the left of a toast.
        /// </summary>
        public string ToToastBarColorClass() =>
            noticeLevel switch
            {
                NoticeLevel.Debug => "border-l-dls-toast-debug",
                NoticeLevel.Information => "border-l-dls-toast-information",
                NoticeLevel.Success => "border-l-dls-toast-success",
                NoticeLevel.Warning => "border-l-dls-toast-warning",
                NoticeLevel.Error or NoticeLevel.Critical => "border-l-dls-toast-error",
                _ => throw new ArgumentOutOfRangeException(nameof(noticeLevel), noticeLevel, null),
            };
    }
}
