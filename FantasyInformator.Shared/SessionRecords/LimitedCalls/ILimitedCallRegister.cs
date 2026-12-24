namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// Knows when each API call was last made, and which limited calls have unsaved data.
/// </summary>
public interface ILimitedCallRegister
{
    /// <summary>
    /// Gets when a call was last made; returns false when that isn't known.
    /// </summary>
    bool TryGetLastCallTime(string callerName, out DateTime lastCallUtc);

    /// <summary>
    /// Sets when a call was last made for one league; returns false when the caller name is empty.
    /// </summary>
    Task<bool> SetLastCallTimeAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime lastCallUtc,
        CancellationToken cancellationToken);

    /// <summary>
    /// Sets when a call without a league was last made; returns false when the caller name is empty.
    /// </summary>
    Task<bool> SetLastCallTimeAsync(
        string callerName,
        DateTime lastCallUtc,
        CancellationToken cancellationToken) =>
        SetLastCallTimeAsync(callerName, string.Empty, lastCallUtc, cancellationToken);

    /// <summary>
    /// Marks a limited call as having unsaved data; the received time is null when it isn't known.
    /// </summary>
    void AddLimitedCallWithUnsavedData(string callerName, DateTime? receivedAtUtc);

    /// <summary>
    /// Marks a limited call as no longer having unsaved data.
    /// </summary>
    void RemoveLimitedCallWithUnsavedData(string callerName);
}
