namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// Holds the last-call time of each limited call, per caller name, and the caller names whose data is fetched but not
/// yet saved.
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
    /// isn't added again.
    /// </summary>
    void AddLimitedCallWithUnsavedData(string callerName);

    /// <summary>
    /// Removes a caller name from the limited calls with unsaved data.
    /// </summary>
    void RemoveLimitedCallWithUnsavedData(string callerName);
}
