namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// Holds the last-call time of each limited call, per call name, and the call names whose data is fetched but not
/// yet saved.
/// </summary>
public interface ILimitedCallRegister
{
    /// <summary>
    /// Gets the UTC time of the last call of <paramref name="callName"/>, and returns false when it isn't known.
    /// </summary>
    bool TryGetLastCallTime(string callName, out DateTime lastCallUtc);

    /// <summary>
    /// Sets the UTC time of the last call of <paramref name="callName"/>.
    /// </summary>
    void SetLastCallTime(string callName, DateTime lastCallUtc);

    /// <summary>
    /// Adds <paramref name="callName"/> to the limited calls with unsaved data. A call name that is already in it
    /// isn't added again.
    /// </summary>
    void AddLimitedCallWithUnsavedData(string callName);
}
