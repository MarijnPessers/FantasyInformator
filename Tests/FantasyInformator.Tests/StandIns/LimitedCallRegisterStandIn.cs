using FantasyInformator.Shared.SessionRecords.LimitedCalls;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// The real limited-call register, which can keep a last-call time out of the state.
/// </summary>
public sealed class LimitedCallRegisterStandIn(ILimitedCallRegister limitedCallRegister, StateStandIns stateStandIns)
    : ILimitedCallRegister
{
    /// <inheritdoc/>
    public bool TryGetLastCallTime(string callerName, out DateTime lastCallUtc) =>
        limitedCallRegister.TryGetLastCallTime(callerName, out lastCallUtc);

    /// <inheritdoc/>
    public Task<bool> SetLastCallTimeAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime lastCallUtc,
        CancellationToken cancellationToken) =>
        stateStandIns.KeepsLastCallTimeOut
            ? Task.FromResult(true)
            : limitedCallRegister.SetLastCallTimeAsync(
                callerName,
                leagueInstanceExternalId,
                lastCallUtc,
                cancellationToken);

    /// <inheritdoc/>
    public void AddLimitedCallWithUnsavedData(string callerName, DateTime? receivedAtUtc) =>
        limitedCallRegister.AddLimitedCallWithUnsavedData(callerName, receivedAtUtc);

    /// <inheritdoc/>
    public void RemoveLimitedCallWithUnsavedData(string callerName) =>
        limitedCallRegister.RemoveLimitedCallWithUnsavedData(callerName);
}
