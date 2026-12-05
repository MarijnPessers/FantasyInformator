namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// Holds the last-call time of each limited call, per call name. The Database sets it, the services read it.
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
}
