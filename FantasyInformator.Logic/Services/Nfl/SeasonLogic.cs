using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Logic.Services.Nfl;

public interface ISeasonLogic
{
    /// <summary>
    /// Fetches the current season and saves it, and returns false when that fails.
    /// </summary>
    Task<bool> FetchSeasonAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the current season from the database, or null when there is none or that fails.
    /// </summary>
    Task<Season?> GetSeasonAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Fetches, saves and gets the current season.
/// </summary>
public class SeasonLogic(
    ISleeperNflService sleeperNflService,
    IDatabaseSeasonService databaseSeasonService) : ISeasonLogic
{
    /// <inheritdoc/>
    public async Task<bool> FetchSeasonAsync(CancellationToken cancellationToken) =>
        await sleeperNflService.GetStateAsync(cancellationToken) is { Data: [_, ..] } fetchedSeasons
        && await databaseSeasonService.SaveAllAsync(fetchedSeasons, cancellationToken);

    /// <inheritdoc/>
    public Task<Season?> GetSeasonAsync(CancellationToken cancellationToken) =>
        databaseSeasonService.GetCurrentAsync(cancellationToken);
}
