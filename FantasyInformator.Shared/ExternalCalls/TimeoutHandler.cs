using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Polly.Timeout;

namespace FantasyInformator.Shared.ExternalCalls;

/// <summary>
/// Runs an external get or command, so a timeout or cancel pins a Warning notice instead of throwing.
/// </summary>
public static class TimeoutHandler
{
    private static readonly CompositeFormat ExternalCallCancelledFormat =
        CompositeFormat.Parse(Texts.ExternalCallCancelledMessage);

    /// <summary>
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it times out or is cancelled.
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
    /// Returns the result of <paramref name="get"/>, or <see langword="null"/> when it times out or is cancelled.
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
    }

    /// <summary>
    /// Returns the result of <paramref name="command"/>, or false when it times out or is cancelled.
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
    /// Returns the result of <paramref name="command"/>, or false when it times out or is cancelled.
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
    }

    private static void PinCancelled(INoticeBoard noticeBoard, string callerName, Exception exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Warning,
            Texts.ExternalCallCancelledHeader,
            string.Format(CultureInfo.CurrentCulture, ExternalCallCancelledFormat, callerName),
            ShowToUser: true,
            exception));
}
