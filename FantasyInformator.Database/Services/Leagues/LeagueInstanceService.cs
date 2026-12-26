using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Database.Services.Leagues;

/// <summary>
/// The database service for league instances.
/// </summary>
public interface ILeagueInstanceService : IEntityService<LeagueInstance>;

/// <summary>
/// The database service for league instances, which saves imported league instances together with their leagues.
/// </summary>
internal class LeagueInstanceService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IImportedDataService importedDataService,
    ILeagueService leagueService)
    : EntityService<LeagueInstance, LeagueInstanceDb>(databaseReadService, databaseWriteService, importedDataService),
    ILeagueInstanceService
{
    /// <inheritdoc/>
    public override async Task<bool> SaveAllAsync(
        ImportedData<LeagueInstance> importedData,
        CancellationToken cancellationToken) =>
        await SaveLeaguesAsync(importedData.Data, cancellationToken)
        && await base.SaveAllAsync(importedData, cancellationToken);

    /// <inheritdoc/>
    protected override IEnumerable<LeagueInstance> Map(IEnumerable<LeagueInstanceDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<LeagueInstanceDb> Map(IEnumerable<LeagueInstance> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<LeagueInstanceDb> Map(
        IEnumerable<LeagueInstance> models,
        EntityMapContext context) =>
        models.Map(context);

    /// <summary>
    /// Gives each imported league instance its league and saves the new leagues, and returns false when that fails.
    /// </summary>
    private async Task<bool> SaveLeaguesAsync(
        IReadOnlyList<LeagueInstance> importedLeagueInstances,
        CancellationToken cancellationToken)
    {
        if (await GetAllAsync(cancellationToken) is not { } existingLeagueInstances
            || await leagueService.GetAllAsync(cancellationToken) is not { } existingLeagues)
        {
            return false;
        }

        LeagueMatcher.SetLeagues(importedLeagueInstances, [.. existingLeagueInstances], [.. existingLeagues]);

        // An existing league is Unchanged, so only the new ones are saved.
        return await leagueService.SaveAllAsync(
            importedLeagueInstances.Select(leagueInstance => leagueInstance.League).OfType<League>(),
            cancellationToken);
    }
}
