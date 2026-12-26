using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets leagues from Sleeper as league instances, each with its league, a season that holds only the year, and its
/// league slots.
/// </summary>
public interface ILeagueService
{
    /// <summary>
    /// Gets the leagues <paramref name="userId"/> plays in during <paramref name="season"/>, or null when that fails.
    /// </summary>
    Task<ImportedData<LeagueInstance>?> GetLeaguesOfUserAsync(
        string userId,
        int season,
        CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeaguesOfUserAsync(string, int, CancellationToken)"/>
    Task<ImportedData<LeagueInstance>?> GetLeaguesOfUserAsync(string userId, int season) =>
        GetLeaguesOfUserAsync(userId, season, CancellationToken.None);

    /// <summary>
    /// Gets the league with <paramref name="leagueId"/>, or null when that fails.
    /// </summary>
    Task<ImportedData<LeagueInstance>?> GetLeagueAsync(string leagueId, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetLeagueAsync(string, CancellationToken)"/>
    Task<ImportedData<LeagueInstance>?> GetLeagueAsync(string leagueId) =>
        GetLeagueAsync(leagueId, CancellationToken.None);
}

/// <summary>
/// Gets league instances.
/// </summary>
internal class LeagueService(IHttpClientFactory httpClientFactory, INoticeBoard noticeBoard)
    : ExternalDataService(noticeBoard), ILeagueService
{
    /// <inheritdoc/>
    public Task<ImportedData<LeagueInstance>?> GetLeaguesOfUserAsync(
        string userId,
        int season,
        CancellationToken cancellationToken) =>
        GetDataAsync(
            token => GetSleeperLeaguesOfUserTextAsync(userId, season, token),
            SleeperJson.ConvertToExternalModels<SleeperModels.League>,
            MapLeagueInstances,
            string.Empty,
            cancellationToken);

    /// <inheritdoc/>
    public Task<ImportedData<LeagueInstance>?> GetLeagueAsync(string leagueId, CancellationToken cancellationToken) =>
        GetDataAsync(
            token => httpClientFactory.GetSleeperLeagueTextAsync(leagueId, token),
            SleeperJson.ConvertToExternalModel<SleeperModels.League>,
            MapLeagueInstances,
            leagueId,
            cancellationToken);

    /// <summary>
    /// Returns the answer text of the leagues-of-a-user call.
    /// </summary>
    private Task<string> GetSleeperLeaguesOfUserTextAsync(
        string userId,
        int season,
        CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync($"user/{userId}/leagues/nfl/{season}", cancellationToken);

    /// <summary>
    /// Maps the external leagues to league instances.
    /// </summary>
    private static IReadOnlyList<LeagueInstance> MapLeagueInstances(
        IReadOnlyList<SleeperModels.League> externalLeagues) =>
        [.. externalLeagues.Select(MapLeagueInstance)];

    /// <summary>
    /// Maps one external league to a league instance with its league, season and league slots.
    /// </summary>
    private static LeagueInstance MapLeagueInstance(SleeperModels.League externalLeague)
    {
        externalLeague.Map(out League league);
        externalLeague.Map(out LeagueInstance leagueInstance);
        externalLeague.Map(out List<LeagueSlot> leagueSlots);

        return new()
        {
            ExternalId = leagueInstance.ExternalId,
            PreviousExternalId = leagueInstance.PreviousExternalId,
            League = league,
            Season = leagueInstance.Season,
            LeagueSlots = leagueSlots,
        };
    }
}
