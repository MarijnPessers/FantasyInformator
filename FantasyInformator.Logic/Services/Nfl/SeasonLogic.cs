using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Logic.Services.Nfl;

public interface ISeasonLogic
{
    /// <summary>
    /// Imports the current season and saves it, and returns false when that fails.
    /// </summary>
    Task<bool> ImportSeasonAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the current season from the database, or null when there is none or that fails.
    /// </summary>
    Task<Season?> GetSeasonAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Imports, saves and gets the current season.
/// </summary>
public class SeasonLogic(
    ISleeperNflService sleeperNflService,
    IDatabaseSeasonService databaseSeasonService) : ISeasonLogic
{
    /// <inheritdoc/>
    public async Task<bool> ImportSeasonAsync(CancellationToken cancellationToken) =>
        await sleeperNflService.GetStateAsync(cancellationToken) is { Data: [_, ..] } importedSeasons
        && await databaseSeasonService.SaveAllAsync(importedSeasons, cancellationToken);

    /// <inheritdoc/>
    public Task<Season?> GetSeasonAsync(CancellationToken cancellationToken) =>
        databaseSeasonService.GetCurrentAsync(cancellationToken);
}
