using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Database.Services.Nfl;

/// <summary>
/// The database service for seasons.
/// </summary>
public interface ISeasonService
{
    /// <summary>
    /// Gets every season, or null when the read fails.
    /// </summary>
    Task<IEnumerable<Season>?> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets the season with the biggest year, or null when there is none or the read fails.
    /// </summary>
    Task<Season?> GetCurrentSeasonAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Saves the imported seasons and their last-call time, and returns false when that fails.
    /// </summary>
    Task<bool> SaveAllAsync(ImportedData<Season> importedData, CancellationToken cancellationToken);
}

internal class SeasonService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IImportedDataService importedDataService)
    : EntityService<Season, SeasonDb>(databaseReadService, databaseWriteService, importedDataService),
    ISeasonService
{
    /// <inheritdoc/>
    public async Task<Season?> GetCurrentSeasonAsync(CancellationToken cancellationToken) =>
        await GetAllAsync(cancellationToken) is { } seasons
            ? FindSeasonWithBiggestYear(seasons)
            : null;

    /// <inheritdoc/>
    protected override IEnumerable<Season> Map(IEnumerable<SeasonDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<SeasonDb> Map(IEnumerable<Season> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<SeasonDb> Map(IEnumerable<Season> models, EntityMapContext context) =>
        models.Map(context);

    /// <summary>
    /// Returns the season with the biggest year, or null when there are no seasons.
    /// </summary>
    private static Season? FindSeasonWithBiggestYear(IEnumerable<Season> seasons) =>
        seasons.MaxBy(season => season.Year);
}
