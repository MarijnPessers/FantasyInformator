using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Polly.Timeout;

namespace FantasyInformator.Shared.ExternalCalls;

/// <summary>
/// Runs an API or database get or command, so a timeout, cancel or database error pins a notice instead of throwing.
/// </summary>
public static class ExternalCallHandler
{
    private static readonly CompositeFormat ExternalCallCancelledFormat =
        CompositeFormat.Parse(Texts.ExternalCallCancelledMessage);

    private static readonly CompositeFormat DatabaseCallFailedFormat =
        CompositeFormat.Parse(Texts.DatabaseCallFailedMessage);

    private static readonly CompositeFormat SaveFailedFormat =
        CompositeFormat.Parse(Texts.SaveFailedMessage);

    /// <summary>
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it gives a database error, times out
    /// or is cancelled.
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
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it gives a database error, times out
    /// or is cancelled.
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
        catch (OperationCanceledException exception)
        {
            PinCancelled(noticeBoard, callerName, exception);

            return null;
        }
        catch (TimeoutRejectedException exception)
        {
            PinCancelled(noticeBoard, callerName, exception);

            return null;
        }
        catch (DbException exception)
        {
            PinDatabaseFailed(noticeBoard, callerName, exception);

            return null;
        }
    }

    /// <summary>
    /// Returns the result of <paramref name="command"/>, or false when it gives a database error, times out or is
    /// cancelled.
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
    /// Returns the result of <paramref name="command"/>, or false when it gives a database error, times out or is
    /// cancelled.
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
        catch (OperationCanceledException exception)
        {
            PinCancelled(noticeBoard, callerName, exception);

            return false;
        }
        catch (TimeoutRejectedException exception)
        {
            PinCancelled(noticeBoard, callerName, exception);

            return false;
        }
        catch (DbException exception)
        {
            PinDatabaseFailed(noticeBoard, callerName, exception);

            return false;
        }
        catch (DbUpdateException exception)
        {
            PinSaveFailed(noticeBoard, callerName, exception);

            return false;
        }
    }

    private static void PinCancelled(INoticeBoard noticeBoard, string callerName, Exception exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Warning,
            Texts.ExternalCallCancelledHeader,
            string.Format(CultureInfo.CurrentCulture, ExternalCallCancelledFormat, callerName),
            ShowToUser: true,
            exception));

    private static void PinDatabaseFailed(INoticeBoard noticeBoard, string callerName, DbException exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Critical,
            Texts.DatabaseCallFailedHeader,
            string.Format(CultureInfo.CurrentCulture, DatabaseCallFailedFormat, callerName),
            ShowToUser: true,
            exception));

    /// <summary>
    /// Pins an Error notice that names the method whose save failed.
    /// </summary>
    private static void PinSaveFailed(INoticeBoard noticeBoard, string callerName, DbUpdateException exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.SaveFailedHeader,
            string.Format(CultureInfo.CurrentCulture, SaveFailedFormat, callerName),
            ShowToUser: true,
            exception));
}
