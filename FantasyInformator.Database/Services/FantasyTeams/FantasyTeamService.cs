using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.FantasyTeams;

/// <summary>
/// The database service for fantasy teams.
/// </summary>
public interface IFantasyTeamService : IEntityService<FantasyTeam>;

internal class FantasyTeamService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IImportedDataService importedDataService)
    : EntityService<FantasyTeam, FantasyTeamDb>(databaseReadService, databaseWriteService, importedDataService),
    IFantasyTeamService
{
    /// <inheritdoc/>
    protected override IEnumerable<FantasyTeam> Map(IEnumerable<FantasyTeamDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<FantasyTeamDb> Map(IEnumerable<FantasyTeam> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<FantasyTeamDb> Map(IEnumerable<FantasyTeam> models, EntityMapContext context) =>
        models.Map(context);
}
