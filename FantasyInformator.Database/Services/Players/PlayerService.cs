using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>;

internal class PlayerService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IImportedDataService importedDataService)
    : EntityService<Player, PlayerDb>(databaseReadService, databaseWriteService, importedDataService),
    IPlayerService
{
    /// <inheritdoc/>
    protected override IEnumerable<Player> Map(IEnumerable<PlayerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> Map(IEnumerable<Player> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> Map(IEnumerable<Player> models, EntityMapContext context) =>
        models.Map(context);
}
