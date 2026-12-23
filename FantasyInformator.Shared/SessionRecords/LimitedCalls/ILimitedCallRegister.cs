namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// Holds the last-call time of each limited call, per caller name, and the limited calls whose data is received but
/// not yet saved.
/// </summary>
public interface ILimitedCallRegister
{
    /// <summary>
    /// Gets the UTC time of the last call of <paramref name="callerName"/>, and returns false when it isn't known.
    /// </summary>
    bool TryGetLastCallTime(string callerName, out DateTime lastCallUtc);

    /// <summary>
    /// Sets the UTC time of the last call of <paramref name="callerName"/>, and returns false with a notice pinned when
    /// the caller name is empty.
    /// </summary>
    bool SetLastCallTime(string callerName, DateTime lastCallUtc);

    /// <summary>
    /// Adds <paramref name="callerName"/> to the limited calls with unsaved data. A caller name that is already in it
    /// only gets the new time.
    /// </summary>
    /// <param name="callerName">The caller name of the limited call.</param>
    /// <param name="receivedAtUtc">The UTC time at which the data was received, or null when it isn't known.</param>
    void AddLimitedCallWithUnsavedData(string callerName, DateTime? receivedAtUtc);

    /// <summary>
    /// Removes a caller name from the limited calls with unsaved data.
    /// </summary>
    void RemoveLimitedCallWithUnsavedData(string callerName);
}
