using FantasyInformator.Domain.Administration;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Resources;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.LimitedCalls;

/// <summary>
/// Reads last-call times from the state, and passes changed last-call times and limited calls with unsaved data on to
/// it.
/// </summary>
public class LimitedCallRegister(ISender<ClientPipeline> sender, IStore store) : ILimitedCallRegister
{
    /// <inheritdoc/>
    public bool TryGetLastCallTime(string callerName, out DateTime lastCallUtc)
    {
        var lastApiCall = store.GetState<ApplicationState>().LastApiCalls.Find(lastApiCall =>
            lastApiCall.CallerName == callerName && string.IsNullOrEmpty(lastApiCall.LeagueInstanceExternalId));
        lastCallUtc = lastApiCall?.CalledAtUtc ?? default;

        return lastApiCall is not null;
    }

    /// <inheritdoc/>
    public async Task<bool> SetLastCallTimeAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime lastCallUtc,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(callerName))
        {
            PinLastCallTimeNotSet();

            return false;
        }

        var lastApiCall = new LastApiCall
        {
            CallerName = callerName,
            LeagueInstanceExternalId = leagueInstanceExternalId,
            CalledAtUtc = lastCallUtc,
        };
        await sender.Send(new ApplicationState.UpdateLastApiCallsAction(lastApiCall), cancellationToken);

        return store.GetState<ApplicationState>().LastApiCalls.Contains(lastApiCall);
    }

    /// <inheritdoc/>
    public void AddLimitedCallWithUnsavedData(string callerName, DateTime? receivedAtUtc) =>
        _ = sender.Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(callerName, receivedAtUtc, IsSaved: false),
            CancellationToken.None).AsTask();

    /// <inheritdoc/>
    public void RemoveLimitedCallWithUnsavedData(string callerName) =>
        _ = sender.Send(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(callerName, ReceivedAtUtc: null, IsSaved: true),
            CancellationToken.None).AsTask();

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
