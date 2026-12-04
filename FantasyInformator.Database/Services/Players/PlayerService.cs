using FantasyInformator.Domain.Administration;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>
{
    /// <summary>
    /// Saves the players and the time of their Sleeper call together, with a JSON file as backup, and returns false
    /// when the save fails.
    /// </summary>
    Task<bool> SaveAllAsync(
        List<Player> players,
        LastSleeperCall lastSleeperCall,
        CancellationToken cancellationToken);
}

internal class PlayerService(IDatabaseReadService databaseReadService)
    : EntityService<Player>(databaseReadService), IPlayerService
{
    /// <inheritdoc/>
    public Task<bool> SaveAllAsync(
        List<Player> players,
        LastSleeperCall lastSleeperCall,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
