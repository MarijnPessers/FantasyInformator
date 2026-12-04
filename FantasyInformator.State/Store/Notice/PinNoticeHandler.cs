using System.Diagnostics;
using FantasyInformator.Shared.Notices;
using FantasyInformator.State.Notices;
using FantasyInformator.State.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
    /// Adds the notice of each <see cref="PinNoticeAction"/> to the end of <see cref="Notices"/> and logs it, and marks
    /// the application as broken when the notice is critical.
    /// </summary>
    public partial class PinNoticeHandler(
        IStore store,
        ISender<ClientPipeline> sender,
        ILogger<PinNoticeHandler> logger,
        IOptions<StateLoggingSettings> stateLoggingSettings)
        : ActionHandler<PinNoticeAction>
    {
        private NoticeState NoticeState => store.GetState<NoticeState>();

        /// <inheritdoc/>
        public override async ValueTask Handle(PinNoticeAction request, CancellationToken cancellationToken)
        {
            var notice = request.Notice;
            NoticeState.Notices = NoticeState.Notices.Add(notice);
            WriteToLog(notice);

            if (notice.Severity == NoticeLevel.Critical)
            {
                await sender.Send(new ApplicationState.MarkApplicationBrokenAction(notice), cancellationToken);
            }
        }

        /// <summary>
        /// Logs the notice at its own level, with its stack trace from
        /// <see cref="StateLoggingSettings.IncludeStackTracingLevel"/> up.
        /// </summary>
        private void WriteToLog(Notice notice)
        {
            var logLevel = notice.Severity.ToLogLevel();

            if (notice.Severity >= stateLoggingSettings.Value.IncludeStackTracingLevel)
            {
                LogNoticeWithStackTrace(
                    logLevel,
                    notice.Exception,
                    notice.Header,
                    notice.Message,
                    notice.TraceId,
                    notice.ActivityName,
                    notice.StackTrace);
            }
            else
            {
                LogNotice(logLevel, notice.Exception, notice.Header, notice.Message, notice.TraceId, notice.ActivityName);
            }
        }

        [LoggerMessage(Message = "{Header}: {Message} (trace {TraceId}, activity {ActivityName})")]
        private partial void LogNotice(
            LogLevel logLevel,
            Exception? exception,
            string header,
            string message,
            ActivityTraceId? traceId,
            string? activityName);

        [LoggerMessage(Message = "{Header}: {Message} (trace {TraceId}, activity {ActivityName})\n{StackTrace}")]
        private partial void LogNoticeWithStackTrace(
            LogLevel logLevel,
            Exception? exception,
            string header,
            string message,
            ActivityTraceId? traceId,
            string? activityName,
            string stackTrace);
    }
}
