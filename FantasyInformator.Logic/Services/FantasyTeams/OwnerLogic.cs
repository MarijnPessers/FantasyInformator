using FantasyInformator.Domain.FantasyTeams;

namespace FantasyInformator.Logic.Services.FantasyTeams;

public interface IOwnerLogic
{
    // Unused: kept as an example.
    /// <summary>
    /// Returns all owners from the database without their teams, or null when that fails.
    /// </summary>
    Task<List<Owner>?> LoadAllOwnersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Loads owners from the database.
/// </summary>
public class OwnerLogic(IDatabaseOwnerService databaseOwnerService) : IOwnerLogic
{
    // Unused: kept as an example.
    /// <inheritdoc/>
    public async Task<List<Owner>?> LoadAllOwnersAsync(CancellationToken cancellationToken) =>
        [.. await databaseOwnerService.GetAll(cancellationToken)];
}
