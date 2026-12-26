using FantasyInformator.Domain.Scoring;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets fantasy scores from Sleeper.
/// </summary>
public interface IScoringService
{
    /// <summary>
    /// Gets the points of all players of the league with <paramref name="leagueId"/> in <paramref name="week"/>,
    /// scored with the scoring of that league, or null when that fails.
    /// </summary>
    Task<ImportedData<FantasyScore>?> GetMatchupsAsync(string leagueId, int week, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetMatchupsAsync(string, int, CancellationToken)"/>
    Task<ImportedData<FantasyScore>?> GetMatchupsAsync(string leagueId, int week) =>
        GetMatchupsAsync(leagueId, week, CancellationToken.None);
}

/// <summary>
/// Gets fantasy scores.
/// </summary>
internal class ScoringService(IHttpClientFactory httpClientFactory, INoticeBoard noticeBoard)
    : ExternalDataService(noticeBoard), IScoringService
{
    /// <inheritdoc/>
    public Task<ImportedData<FantasyScore>?> GetMatchupsAsync(
        string leagueId,
        int week,
        CancellationToken cancellationToken) =>
        GetDataAsync(
            token => GetSleeperMatchupsTextAsync(leagueId, week, token),
            SleeperJson.ConvertToExternalModels<SleeperModels.Matchup>,
            MapFantasyScores,
            leagueId,
            cancellationToken);

    /// <summary>
    /// Returns the answer text of the matchups call.
    /// </summary>
    private Task<string> GetSleeperMatchupsTextAsync(string leagueId, int week, CancellationToken cancellationToken) =>
        httpClientFactory.GetSleeperTextAsync($"league/{leagueId}/matchups/{week}", cancellationToken);

    /// <summary>
    /// Maps the matchups to one list of fantasy scores.
    /// </summary>
    private static IReadOnlyList<FantasyScore> MapFantasyScores(IReadOnlyList<SleeperModels.Matchup> matchups) =>
        [.. matchups.Map().SelectMany(fantasyScores => fantasyScores)];
}
