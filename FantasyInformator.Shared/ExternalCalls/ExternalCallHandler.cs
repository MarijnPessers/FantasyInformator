using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Polly.Timeout;

namespace FantasyInformator.Shared.ExternalCalls;

/// <summary>
/// Runs an API or database get or command, so any exception pins a notice instead of throwing.
/// </summary>
public static class ExternalCallHandler
{
    private static readonly CompositeFormat ExternalCallCancelledFormat =
        CompositeFormat.Parse(Texts.ExternalCallCancelledMessage);

    private static readonly CompositeFormat DatabaseCallFailedFormat =
        CompositeFormat.Parse(Texts.DatabaseCallFailedMessage);

    private static readonly CompositeFormat ExternalCallUnhandledFormat =
        CompositeFormat.Parse(Texts.ExternalCallUnhandledMessage);

    /// <summary>
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it throws.
    /// </summary>
    /// <param name="caller">The object whose class and calling method the notice names.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    public static Task<T?> GetAsync<T>(
        Func<CancellationToken, Task<T>> get,
        object caller,
        INoticeBoard noticeBoard,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
        where T : class =>
        GetAsync(get, caller.GetType().CreateCallerName(methodName), noticeBoard, cancellationToken);

    /// <summary>
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it throws.
    /// </summary>
    /// <param name="callerName">The caller name the notice names.</param>
    public static async Task<T?> GetAsync<T>(
        Func<CancellationToken, Task<T>> get,
        string callerName,
        INoticeBoard noticeBoard,
        CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            return await get(cancellationToken);
        }
        catch (Exception exception)
        {
            PinFailure(noticeBoard, callerName, exception);

            return null;
        }
    }

    /// <summary>
    /// Returns the result of <paramref name="command"/>, or false when it throws.
    /// </summary>
    /// <param name="caller">The object whose class and calling method the notice names.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    public static Task<bool> RunCommandAsync(
        Func<CancellationToken, Task<bool>> command,
        object caller,
        INoticeBoard noticeBoard,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "") =>
        RunCommandAsync(command, caller.GetType().CreateCallerName(methodName), noticeBoard, cancellationToken);

    /// <summary>
    /// Returns the result of <paramref name="command"/>, or false when it throws.
    /// </summary>
    /// <param name="callerName">The caller name the notice names.</param>
    public static async Task<bool> RunCommandAsync(
        Func<CancellationToken, Task<bool>> command,
        string callerName,
        INoticeBoard noticeBoard,
        CancellationToken cancellationToken)
    {
        try
        {
            return await command(cancellationToken);
        }
        catch (Exception exception)
        {
            PinFailure(noticeBoard, callerName, exception);

            return false;
        }
    }

    /// <summary>
    /// Pins a Warning notice for a timeout or cancel, and a Critical notice for a database error or any other exception.
    /// </summary>
    private static void PinFailure(INoticeBoard noticeBoard, string callerName, Exception exception) =>
        noticeBoard.Pin(exception switch
        {
            OperationCanceledException or TimeoutRejectedException => new Notice(
                NoticeLevel.Warning,
                Texts.ExternalCallCancelledHeader,
                string.Format(CultureInfo.CurrentCulture, ExternalCallCancelledFormat, callerName),
                ShowToUser: true,
                exception),
            DbException => new Notice(
                NoticeLevel.Critical,
                Texts.DatabaseCallFailedHeader,
                string.Format(CultureInfo.CurrentCulture, DatabaseCallFailedFormat, callerName),
                ShowToUser: true,
                exception),
            _ => new Notice(
                NoticeLevel.Critical,
                Texts.ExternalCallUnhandledHeader,
                string.Format(
                    CultureInfo.CurrentCulture,
                    ExternalCallUnhandledFormat,
                    callerName,
                    exception.GetType().FullName),
                ShowToUser: true,
                exception),
        });
}
