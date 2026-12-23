using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Logic.Services.Startup;

public interface IStartupLogic
{
    /// <summary>
    /// Wakes the database, and returns false when it doesn't answer.
    /// </summary>
    Task<bool> WakeUpDatabaseAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Checks for unsaved limited-call data.
    /// </summary>
    Task CheckForUnsavedLimitedCallDataAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Wakes the database and checks for unsaved limited-call data.
/// </summary>
public class StartupLogic(
    IDatabaseWakeUpService databaseWakeUpService,
    IUnsavedLimitedCallDataChecker unsavedLimitedCallDataChecker) : IStartupLogic
{
    /// <inheritdoc/>
    public Task<bool> WakeUpDatabaseAsync(CancellationToken cancellationToken) =>
        databaseWakeUpService.WakeUpAsync(cancellationToken);

    /// <inheritdoc/>
    public Task CheckForUnsavedLimitedCallDataAsync(CancellationToken cancellationToken) =>
        unsavedLimitedCallDataChecker.RegisterLimitedCallsWithUnsavedDataAsync(cancellationToken);
}
