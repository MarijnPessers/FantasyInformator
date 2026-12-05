using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.App.Components.Styling;

/// <summary>
/// Turns a <see cref="NoticeLevel"/> into a color.
/// </summary>
public static class NoticeLevelExtensions
{
    extension(NoticeLevel noticeLevel)
    {
        /// <summary>
        /// Returns the color that shows this level, such as <see cref="ColorVariant.Danger"/> for an error.
        /// </summary>
        public ColorVariant ToColorVariant() =>
            noticeLevel switch
            {
                NoticeLevel.Debug => ColorVariant.Secondary,
                NoticeLevel.Information => ColorVariant.Info,
                NoticeLevel.Success => ColorVariant.Success,
                NoticeLevel.Warning => ColorVariant.Warning,
                NoticeLevel.Error => ColorVariant.Danger,
                NoticeLevel.Critical => ColorVariant.Dark,
                _ => throw new ArgumentOutOfRangeException(nameof(noticeLevel), noticeLevel, null),
            };
    }
}
