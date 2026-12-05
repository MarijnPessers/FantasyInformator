using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.Extensions.Logging;

namespace FantasyInformator.State.Notices;

/// <summary>
/// Turns a <see cref="NoticeLevel"/> into a <see cref="LogLevel"/>.
/// </summary>
public static class NoticeLevelExtensions
{
    extension(NoticeLevel noticeLevel)
    {
        /// <summary>
        /// Returns the log level for this level: the one with the same name, and Information for Success.
        /// </summary>
        public LogLevel ToLogLevel() =>
            noticeLevel switch
            {
                NoticeLevel.Debug => LogLevel.Debug,
                NoticeLevel.Information => LogLevel.Information,
                NoticeLevel.Success => LogLevel.Information,
                NoticeLevel.Warning => LogLevel.Warning,
                NoticeLevel.Error => LogLevel.Error,
                NoticeLevel.Critical => LogLevel.Critical,
                _ => throw new ArgumentOutOfRangeException(nameof(noticeLevel), noticeLevel, null),
            };
    }
}
