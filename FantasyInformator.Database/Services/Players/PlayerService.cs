using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>
{
    /// <summary>
    /// Saves the players and, with a caller name, its last-call time; returns false with a notice when that fails.
    /// </summary>
    Task<bool> SaveAllAsync(ImportedData<Player> importedPlayers, CancellationToken cancellationToken);
}

internal class PlayerService(IDatabaseReadService databaseReadService, IDatabaseWriteService databaseWriteService)
    : EntityService<Player, PlayerDb>(databaseReadService, databaseWriteService), IPlayerService
{
    /// <inheritdoc/>
    public Task<bool> SaveAllAsync(ImportedData<Player> importedPlayers, CancellationToken cancellationToken) =>
        throw new NotImplementedException(
            $"Steps 17 to 22: save {importedPlayers.Data.Count} players from {importedPlayers.Timestamp:O}.");

    /// <inheritdoc/>
    protected override IEnumerable<Player> CreateModels(IEnumerable<PlayerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> CreateDatabaseModels(IEnumerable<Player> models) =>
        models.Map();
}
