using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Text;
using FantasyInformator.Logic.Resources;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Logic.LimitedCalls;

/// <summary>
/// Stands in for a service, passes each call on to it, and handles the <see cref="LimitedCallException"/> a call
/// throws when the last-call time of its limited call isn't known yet.
/// </summary>
public class LimitedCallProxy : DispatchProxy
{
    /// <summary>
    /// The InvokeAsync methods made so far, one per class of data a service method returns, so each one is made only
    /// once.
    /// </summary>
    private static readonly ConcurrentDictionary<Type, MethodInfo> InvokeAsyncMethods = new();

    /// <summary>
    /// Read as InvokeAsync + MethodInfo: data about the method <see cref="InvokeAsync{T}"/>.
    /// </summary>
    private static readonly MethodInfo InvokeAsyncMethodInfo = typeof(LimitedCallProxy)
        .GetMethod(nameof(InvokeAsync), BindingFlags.Instance | BindingFlags.Public)!;

    private static readonly CompositeFormat LastApiCallNotLoadedFormat =
        CompositeFormat.Parse(Texts.LastApiCallNotLoadedMessage);

    private object _service = null!;
    private IDatabaseLastApiCallService _lastApiCallService = null!;
    private INoticeBoard _noticeBoard = null!;

    /// <summary>
    /// Makes a proxy that implements <paramref name="serviceType"/>, passes each call on to <paramref name="service"/>,
    /// loads a missing last-call time through <paramref name="lastApiCallService"/>, and pins a notice on
    /// <paramref name="noticeBoard"/> when that fails.
    /// </summary>
    public static object Create(
        Type serviceType,
        object service,
        IDatabaseLastApiCallService lastApiCallService,
        INoticeBoard noticeBoard)
    {
        var proxy = (LimitedCallProxy)Create(serviceType, typeof(LimitedCallProxy));
        proxy._service = service;
        proxy._lastApiCallService = lastApiCallService;
        proxy._noticeBoard = noticeBoard;

        return proxy;
    }

    /// <summary>
    /// Calls <paramref name="targetMethod"/> on the service and returns its data, and is public so
    /// <see cref="InvokeAsyncMethodInfo"/> finds it among the public methods.
    /// </summary>
    public async Task<T> InvokeAsync<T>(MethodInfo targetMethod, object?[]? args)
    {
        try
        {
            return await (Task<T>)InvokeService(targetMethod, args)!;
        }
        catch (LimitedCallException exception) when (exception.CallName is not null)
        {
            var isLoaded = await _lastApiCallService.LoadLastCallTimeAsync(
                exception.CallName,
                FindCancellationToken(args));

            if (!isLoaded)
            {
                _noticeBoard.Pin(new Notice(
                    NoticeLevel.Error,
                    Texts.LastApiCallNotLoadedHeader,
                    string.Format(CultureInfo.CurrentCulture, LastApiCallNotLoadedFormat, exception.CallName),
                    ShowToUser: true,
                    exception));

                return default!;
            }

            throw new NotImplementedException("Step 9: call the service again.");
        }
    }

    /// <inheritdoc/>
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        var returnType = targetMethod.ReturnType;

        if (!returnType.IsGenericType || returnType.GetGenericTypeDefinition() != typeof(Task<>))
        {
            return InvokeService(targetMethod, args);
        }

        // Takes the InvokeAsync for the data class from the field InvokeAsyncMethods, and makes it on first use.
        var invokeAsync = InvokeAsyncMethods.GetOrAdd(
            returnType.GetGenericArguments()[0],
            dataType => InvokeAsyncMethodInfo.MakeGenericMethod(dataType));

        return invokeAsync.Invoke(this, BindingFlags.DoNotWrapExceptions, null, [targetMethod, args], null);
    }

    /// <summary>
    /// Calls <paramref name="targetMethod"/> on the service, and throws its exceptions as they are.
    /// </summary>
    private object? InvokeService(MethodInfo targetMethod, object?[]? args) =>
        targetMethod.Invoke(_service, BindingFlags.DoNotWrapExceptions, null, args, null);

    /// <summary>
    /// Returns the cancellation token in <paramref name="args"/>, or <see cref="CancellationToken.None"/> when the call
    /// has none.
    /// </summary>
    private static CancellationToken FindCancellationToken(object?[]? args) =>
        args?.OfType<CancellationToken>().FirstOrDefault() ?? CancellationToken.None;
}
