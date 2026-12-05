using System.Collections.Concurrent;
using System.Collections.Immutable;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.LimitedCalls;

/// <summary>
/// Holds the last-call time of each limited call, and after every change sends
/// <see cref="ApplicationState.UpdateLastApiCallsAction"/> with all of them, without waiting for it.
/// </summary>
public class LimitedCallRegister(ISender<ClientPipeline> sender) : ILimitedCallRegister
{
    private readonly ConcurrentDictionary<string, DateTime> _lastCallTimes = new();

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
}
