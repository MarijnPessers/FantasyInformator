using System.Collections.Concurrent;
using System.Collections.Immutable;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Resources;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.LimitedCalls;

/// <summary>
/// Used to communicate between deeper parts of the application and State.
/// Holds the last-call time of each limited call and the limited calls whose data is received but not yet saved. After
/// every change it sends <see cref="ApplicationState.UpdateLastApiCallsAction"/> or
/// <see cref="ApplicationState.UpdateLimitedCallsWithUnsavedDataAction"/> with all of them, without waiting for it.
/// </summary>
public class LimitedCallRegister(ISender<ClientPipeline> sender) : ILimitedCallRegister
{
    private readonly ConcurrentDictionary<string, DateTime> _lastCallTimes = new();

    private readonly Lock _limitedCallsWithUnsavedDataLock = new();

    private ImmutableDictionary<string, DateTime?> _limitedCallsWithUnsavedData =
        ImmutableDictionary<string, DateTime?>.Empty;

    /// <inheritdoc/>
    public bool TryGetLastCallTime(string callerName, out DateTime lastCallUtc) =>
        _lastCallTimes.TryGetValue(callerName, out lastCallUtc);

    /// <inheritdoc/>
    public bool SetLastCallTime(string callerName, DateTime lastCallUtc)
    {
        if (string.IsNullOrWhiteSpace(callerName))
        {
            PinLastCallTimeNotSet();

            return false;
        }

        _lastCallTimes[callerName] = lastCallUtc;
        _ = sender.Send(
            new ApplicationState.UpdateLastApiCallsAction(_lastCallTimes.ToImmutableDictionary()),
            CancellationToken.None).AsTask();

        return true;
    }

    /// <inheritdoc/>
    public void AddLimitedCallWithUnsavedData(string callerName, DateTime? receivedAtUtc)
    {
        ImmutableDictionary<string, DateTime?> limitedCallsWithUnsavedData;

        lock (_limitedCallsWithUnsavedDataLock)
        {
            limitedCallsWithUnsavedData = _limitedCallsWithUnsavedData =
                _limitedCallsWithUnsavedData.SetItem(callerName, receivedAtUtc);
        }

        _ = sender.Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(limitedCallsWithUnsavedData),
            CancellationToken.None).AsTask();
    }

    /// <inheritdoc/>
    public void RemoveLimitedCallWithUnsavedData(string callerName)
    {
        ImmutableDictionary<string, DateTime?> limitedCallsWithUnsavedData;

        lock (_limitedCallsWithUnsavedDataLock)
        {
            limitedCallsWithUnsavedData = _limitedCallsWithUnsavedData =
                _limitedCallsWithUnsavedData.Remove(callerName);
        }

        _ = sender.Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(limitedCallsWithUnsavedData),
            CancellationToken.None).AsTask();
    }

    /// <summary>
    /// Pins an Error notice that a last-call time isn't set, because it has no caller name.
    /// </summary>
    private void PinLastCallTimeNotSet() =>
        _ = sender.Send(
            new NoticeState.PinNoticeAction(new Notice(
                NoticeLevel.Error,
                Texts.LastCallTimeNotSetHeader,
                Texts.LastCallTimeNotSetMessage,
                ShowToUser: true,
                null)),
            CancellationToken.None).AsTask();
}
