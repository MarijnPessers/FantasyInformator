namespace FantasyInformator.Database.Services.Administration;

/// <summary>
/// The database service for the last-call time of each limited call.
/// </summary>
public interface ILastApiCallService
{
    /// <summary>
    /// Loads the last-call time of <paramref name="callName"/> from the database into the limited-call register, and
    /// returns false when that fails.
    /// </summary>
    Task<bool> LoadLastCallTimeAsync(string callName, CancellationToken cancellationToken);
}

/// <summary>
/// Loads last-call times from the database into the limited-call register.
/// </summary>
internal class LastApiCallService : ILastApiCallService
{
    /// <inheritdoc/>
    public Task<bool> LoadLastCallTimeAsync(string callName, CancellationToken cancellationToken) =>
        throw new NotImplementedException("Steps 7 and 8: read the record and put its time in the register.");
}
