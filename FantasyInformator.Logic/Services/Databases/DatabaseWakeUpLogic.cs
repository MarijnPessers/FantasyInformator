namespace FantasyInformator.Logic.Services.Databases;

public interface IDatabaseWakeUpLogic
{
    /// <summary>
    /// Wakes the database, and returns false when it doesn't answer.
    /// </summary>
    Task<bool> WakeUpAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Wakes the database.
/// </summary>
public class DatabaseWakeUpLogic(IDatabaseWakeUpService databaseWakeUpService) : IDatabaseWakeUpLogic
{
    /// <inheritdoc/>
    public Task<bool> WakeUpAsync(CancellationToken cancellationToken) =>
        databaseWakeUpService.WakeUpAsync(cancellationToken);
}
