using FantasyInformator.Domain.Nfl;
using FantasyInformator.Shared.Attributes;

namespace FantasyInformator.Logic.Services.Nfl;

public interface ISeasonLogic
{
    /// <summary>
    /// Imports the current season and saves it, and returns false when that fails.
    /// </summary>
    Task<bool> ImportSeasonAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns all seasons from the database, or null when that fails.
    /// </summary>
    Task<List<Season>?> GetAllSeasonsAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Imports and saves the current season, and gets all seasons.
/// </summary>
public class SeasonLogic(
    ISleeperNflService sleeperNflService,
    IDatabaseSeasonService databaseSeasonService) : ISeasonLogic
{
    /// <inheritdoc/>
    [RunParallel(false)]
    public async Task<bool> ImportSeasonAsync(CancellationToken cancellationToken) =>
        await sleeperNflService.GetStateAsync(cancellationToken) is { Data: [_, ..] } importedSeasons
        && await databaseSeasonService.SaveAllAsync(importedSeasons, cancellationToken);

    /// <inheritdoc/>
    [RunParallel(true)]
    public async Task<List<Season>?> GetAllSeasonsAsync(CancellationToken cancellationToken) =>
        await databaseSeasonService.GetAllAsync(cancellationToken) is { } seasons ? [.. seasons] : null;
}
