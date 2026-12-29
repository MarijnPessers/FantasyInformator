using System.Diagnostics;
using System.Reflection;
using System.Transactions;
using FantasyInformator.State.Store;
using TimeWarp.State;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// Stands in front of the real store, and throws when a save updates the last-call time in the state.
/// </summary>
public class StoreProxy : DispatchProxy
{
    private IStore _store = null!;

    /// <summary>
    /// Makes the proxy around the real store.
    /// </summary>
    public static IStore CreateProxy(IStore store)
    {
        var proxy = Create<IStore, StoreProxy>();
        ((StoreProxy)(object)proxy)._store = store;

        return proxy;
    }

    /// <inheritdoc/>
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        return IsLastCallTimeSaved()
            ? throw new InvalidOperationException("TestStateFailure")
            : targetMethod.Invoke(_store, BindingFlags.DoNotWrapExceptions, null, args, null);
    }

    /// <summary>
    /// Returns true when the running action updates the last-call time inside the transaction of a save.
    /// </summary>
    private static bool IsLastCallTimeSaved() =>
        Transaction.Current is not null
        && Activity.Current?.OperationName == nameof(ApplicationState.UpdateLastApiCallsAction);
}
