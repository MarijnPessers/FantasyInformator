using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.Leagues;

/// <summary>
/// The database service for leagues.
/// </summary>
public interface ILeagueService : IEntityService<League>;

internal class LeagueService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IImportedDataService importedDataService)
    : EntityService<League, LeagueDb>(databaseReadService, databaseWriteService, importedDataService),
    ILeagueService
{
    /// <inheritdoc/>
    protected override IEnumerable<League> Map(IEnumerable<LeagueDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<LeagueDb> Map(IEnumerable<League> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<LeagueDb> Map(IEnumerable<League> models, EntityMapContext context) =>
        models.Map(context);
}
