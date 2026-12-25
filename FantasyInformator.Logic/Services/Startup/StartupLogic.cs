using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Logic.Services.Startup;

public interface IStartupLogic
{
    /// <summary>
    /// Wakes the database, and returns false when it doesn't answer.
    /// </summary>
    Task<bool> WakeUpDatabaseAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Loads the last-call times of all existing API calls, and returns false when that fails.
    /// </summary>
    Task<bool> LoadLastCallTimesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Checks for unsaved limited-call data.
    /// </summary>
    Task CheckForUnsavedLimitedCallDataAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Wakes the database, loads the last-call times and checks for unsaved limited-call data.
/// </summary>
public class StartupLogic(
    IDatabaseWakeUpService databaseWakeUpService,
    IDatabaseLastApiCallService databaseLastApiCallService,
    IUnsavedLimitedCallDataChecker unsavedLimitedCallDataChecker) : IStartupLogic
{
    /// <inheritdoc/>
    [RunParallel(true)]
    public Task<bool> WakeUpDatabaseAsync(CancellationToken cancellationToken) =>
        databaseWakeUpService.WakeUpAsync(cancellationToken);

    /// <inheritdoc/>
    [RunParallel(true)]
    public Task<bool> LoadLastCallTimesAsync(CancellationToken cancellationToken) =>
        databaseLastApiCallService.LoadAllAsync(cancellationToken);

    /// <inheritdoc/>
    [RunParallel(true)]
    public Task CheckForUnsavedLimitedCallDataAsync(CancellationToken cancellationToken) =>
        unsavedLimitedCallDataChecker.RegisterLimitedCallsWithUnsavedDataAsync(cancellationToken);
}
