namespace FantasyInformator.Shared.SessionRecords.LimitedCalls;

/// <summary>
/// A limited call whose data is received but not yet saved.
/// </summary>
public class UnsavedLimitedCall
{
    public required string CallerName { get; set; }

    /// <summary>
    /// The UTC time at which the data was received, or null when the data file can't be read.
    /// </summary>
    public DateTime? ReceivedAtUtc { get; set; }
}
