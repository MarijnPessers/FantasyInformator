using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.FantasyTeams;

/// <summary>
/// The database service for owners.
/// </summary>
public interface IOwnerService : IEntityService<Owner>;

internal class OwnerService(IDatabaseReadService databaseReadService, IDatabaseWriteService databaseWriteService)
    : EntityService<Owner, OwnerDb>(databaseReadService, databaseWriteService), IOwnerService
{
    /// <inheritdoc/>
    protected override IEnumerable<Owner> CreateModels(IEnumerable<OwnerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<OwnerDb> CreateDatabaseModels(IEnumerable<Owner> models) =>
        models.Map();
}
