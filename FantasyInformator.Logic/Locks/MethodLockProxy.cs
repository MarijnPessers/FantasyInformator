using System.Collections.Concurrent;
using System.Reflection;

namespace FantasyInformator.Logic.Locks;

/// <summary>
/// Stands in for a Logic class, and makes a second run of a method wait until the first one ends.
/// </summary>
public class MethodLockProxy : DispatchProxy
{
    /// <summary>
    /// A list of locks, one per Logic method.
    /// </summary>
    private static readonly ConcurrentDictionary<MethodInfo, SemaphoreSlim> MethodLocks = new();

    /// <summary>
    /// Read as RunMethodWithLockAsync + MethodInfo: data about that method.
    /// </summary>
    private static readonly MethodInfo RunMethodWithLockAsyncMethodInfo = typeof(MethodLockProxy)
        .GetMethod(nameof(RunMethodWithLockAsync), BindingFlags.Instance | BindingFlags.Public)!;

    private object _logicService = null!;

    /// <summary>
    /// Makes a proxy that stands in for a Logic class.
    /// </summary>
    public static object CreateProxy(Type logicServiceType, object logicService)
    {
        var proxy = (MethodLockProxy)Create(logicServiceType, typeof(MethodLockProxy));
        proxy._logicService = logicService;

        return proxy;
    }

    /// <summary>
    /// Waits for the lock of the method, runs the method and opens the lock.
    /// </summary>
    public async Task<T> RunMethodWithLockAsync<T>(MethodInfo targetMethod, object?[]? args)
    {
        var methodLock = GetMethodLock(targetMethod);
        await methodLock.WaitAsync();

        try
        {
            var run = (Task)RunMethod(targetMethod, args)!;
            await run;

            return run is Task<T> runWithData ? await runWithData : default!;
        }
        finally
        {
            _ = methodLock.Release();
        }
    }

    /// <inheritdoc/>
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        // The class of data the method returns, or object when it returns none.
        var dataType = targetMethod.ReturnType.GetGenericArguments().FirstOrDefault() ?? typeof(object);

        return RunMethodWithLockAsyncMethodInfo
            .MakeGenericMethod(dataType)
            .Invoke(this, BindingFlags.DoNotWrapExceptions, null, [targetMethod, args], null);
    }

    /// <summary>
    /// Returns the lock of the method, the same one for all user sessions, and makes it on first use.
    /// </summary>
    private static SemaphoreSlim GetMethodLock(MethodInfo targetMethod) =>
        MethodLocks.GetOrAdd(targetMethod, _ => new SemaphoreSlim(1, 1));

    /// <summary>
    /// Runs the method on the Logic class.
    /// </summary>
    private object? RunMethod(MethodInfo targetMethod, object?[]? args) =>
        targetMethod.Invoke(_logicService, BindingFlags.DoNotWrapExceptions, null, args, null);
}
