using FantasyInformator.Domain.FantasyTeams;

namespace FantasyInformator.Logic.Services.FantasyTeams;

public interface IOwnerLogic
{
    // Unused: kept as an example.
    /// <summary>
    /// Returns all owners from the database without their teams, or null when that fails.
    /// </summary>
    Task<List<Owner>?> GetAllOwnersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Gets owners from the database.
/// </summary>
public class OwnerLogic(IDatabaseOwnerService databaseOwnerService) : IOwnerLogic
{
    // Unused: kept as an example.
    /// <inheritdoc/>
    public async Task<List<Owner>?> GetAllOwnersAsync(CancellationToken cancellationToken) =>
        await databaseOwnerService.GetAllAsync(cancellationToken) is { } owners ? [.. owners] : null;
}
