using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using TimeWarp.State;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// Makes the wrappers around the real limited-call register and the store, and holds what they must do.
/// </summary>
public sealed class StateStandIns
{
    /// <summary>
    /// Keeps every last-call time out of the state when true, though the register says it is set.
    /// </summary>
    public bool KeepsLastCallTimeOut { get; set; }

    /// <summary>
    /// Makes the state throw when a save updates its last-call time, when true.
    /// </summary>
    public bool FailsOnUpdate { get; set; }

    /// <summary>
    /// Puts the wrapper around the real limited-call register.
    /// </summary>
    public ILimitedCallRegister WrapLimitedCallRegister(ILimitedCallRegister limitedCallRegister) =>
        new LimitedCallRegisterStandIn(limitedCallRegister, this);

    /// <summary>
    /// Puts the wrapper around the store when the state must throw, and otherwise returns the store itself.
    /// </summary>
    public IStore WrapStore(IStore store) => FailsOnUpdate ? StoreProxy.CreateProxy(store) : store;
}
