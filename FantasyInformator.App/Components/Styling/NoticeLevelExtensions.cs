using FantasyInformator.Shared.Notices;

namespace FantasyInformator.App.Components.Styling;

public static class NoticeLevelExtensions
{
    extension(NoticeLevel noticeLevel)
    {
        /// <summary>
        /// The color that shows this level, for example <see cref="ColorVariant.Danger"/> for an error.
        /// </summary>
        public ColorVariant ToColorVariant() =>
            noticeLevel switch
            {
                NoticeLevel.Debug => ColorVariant.Secondary,
                NoticeLevel.Information => ColorVariant.Info,
                NoticeLevel.Success => ColorVariant.Success,
                NoticeLevel.Warning => ColorVariant.Warning,
                NoticeLevel.Error => ColorVariant.Danger,
                _ => throw new ArgumentOutOfRangeException(nameof(noticeLevel), noticeLevel, null),
            };
    }
}
