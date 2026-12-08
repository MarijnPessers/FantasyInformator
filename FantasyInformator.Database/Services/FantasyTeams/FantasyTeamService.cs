using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.FantasyTeams;

/// <summary>
/// The database service for fantasy teams.
/// </summary>
public interface IFantasyTeamService : IEntityService<FantasyTeam>;

internal class FantasyTeamService(IDatabaseReadService databaseReadService, IDatabaseWriteService databaseWriteService)
    : EntityService<FantasyTeam, FantasyTeamDb>(databaseReadService, databaseWriteService), IFantasyTeamService
{
    /// <inheritdoc/>
    protected override IEnumerable<FantasyTeam> CreateModels(IEnumerable<FantasyTeamDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<FantasyTeamDb> CreateDatabaseModels(IEnumerable<FantasyTeam> models) =>
        models.Map();
}
