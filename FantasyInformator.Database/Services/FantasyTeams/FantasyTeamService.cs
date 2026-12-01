using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.FantasyTeams;

/// <summary>
/// The database service for fantasy teams.
/// </summary>
public interface IFantasyTeamService : IEntityService<FantasyTeam>;

internal class FantasyTeamService(IDatabaseReadService databaseReadService)
    : EntityService<FantasyTeam>(databaseReadService), IFantasyTeamService;
