using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets the current season and week from Sleeper.
/// </summary>
public interface INflService
{
    /// <summary>
    /// Gets the current season and week, or null when that fails.
    /// </summary>
    Task<ImportedData<Season>?> GetStateAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetStateAsync(CancellationToken)"/>
    Task<ImportedData<Season>?> GetStateAsync() =>
        GetStateAsync(CancellationToken.None);
}

/// <summary>
/// Gets the current season and week.
/// </summary>
internal class NflService(IHttpClientFactory httpClientFactory, INoticeBoard noticeBoard)
    : ExternalDataService(noticeBoard), INflService
{
    /// <inheritdoc/>
    public Task<ImportedData<Season>?> GetStateAsync(CancellationToken cancellationToken) =>
        GetDataAsync(
            GetSleeperStateTextAsync,
            SleeperJson.ConvertToExternalModel<SleeperModels.State>,
            MapSeason,
            string.Empty,
            cancellationToken);

    /// <summary>
    /// Returns the answer text of the state call.
    /// </summary>
    private Task<string> GetSleeperStateTextAsync(CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync("state/nfl", cancellationToken);

    /// <summary>
    /// Maps the state to a season with its current week.
    /// </summary>
    private static IReadOnlyList<Season> MapSeason(IReadOnlyList<SleeperModels.State> states) =>
        [.. states.Map()];
}
