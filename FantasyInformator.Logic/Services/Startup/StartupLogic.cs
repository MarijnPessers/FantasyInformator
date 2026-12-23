using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Logic.Services.Startup;

public interface IStartupLogic
{
    /// <summary>
    /// Wakes the database, then checks for unsaved limited-call data; returns false when the database doesn't answer.
    /// </summary>
    Task<bool> StartUpAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Wakes the database and checks for unsaved limited-call data.
/// </summary>
public class StartupLogic(
    IDatabaseWakeUpService databaseWakeUpService,
    IUnsavedLimitedCallDataChecker unsavedLimitedCallDataChecker) : IStartupLogic
{
    /// <inheritdoc/>
    public async Task<bool> StartUpAsync(CancellationToken cancellationToken)
    {
        if (!await databaseWakeUpService.WakeUpAsync(cancellationToken))
        {
            return false;
        }

        await unsavedLimitedCallDataChecker.RegisterLimitedCallsWithUnsavedDataAsync(cancellationToken);

        return true;
    }
}
