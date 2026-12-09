using System.Collections.Concurrent;
using System.Collections.Immutable;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.LimitedCalls;

/// <summary>
/// Used to communicate between deeper parts of the application and State.
/// Holds the last-call time of each limited call and the call names whose data is fetched but not yet saved. After
/// every change it sends <see cref="ApplicationState.UpdateLastApiCallsAction"/> or
/// <see cref="ApplicationState.UpdateLimitedCallsWithUnsavedDataAction"/> with all of them, without waiting for it.
/// </summary>
public class LimitedCallRegister(ISender<ClientPipeline> sender) : ILimitedCallRegister
{
    private readonly ConcurrentDictionary<string, DateTime> _lastCallTimes = new();

    private readonly Lock _limitedCallsWithUnsavedDataLock = new();

    private ImmutableHashSet<string> _limitedCallsWithUnsavedData = [];

    /// <inheritdoc/>
    public bool TryGetLastCallTime(string callName, out DateTime lastCallUtc) =>
        _lastCallTimes.TryGetValue(callName, out lastCallUtc);

    /// <inheritdoc/>
    public void SetLastCallTime(string callName, DateTime lastCallUtc)
    {
        _lastCallTimes[callName] = lastCallUtc;
        _ = sender.Send(
            new ApplicationState.UpdateLastApiCallsAction(_lastCallTimes.ToImmutableDictionary()),
            CancellationToken.None);
    }

    /// <inheritdoc/>
    public void AddLimitedCallWithUnsavedData(string callName)
    {
        ImmutableHashSet<string> limitedCallsWithUnsavedData;

        lock (_limitedCallsWithUnsavedDataLock)
        {
            limitedCallsWithUnsavedData = _limitedCallsWithUnsavedData = _limitedCallsWithUnsavedData.Add(callName);
        }

        _ = sender.Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(limitedCallsWithUnsavedData),
            CancellationToken.None);
    }
}
