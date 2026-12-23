using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Service.Sleeper.Extensions;

/// <summary>
/// Gets answer text from the Sleeper API.
/// </summary>
public static class SleeperHttpClientFactoryExtensions
{
    extension(IHttpClientFactory httpClientFactory)
    {
        /// <summary>
        /// Returns the answer text of a GET to <paramref name="path"/>, such as <c>players/nfl</c>, on the Sleeper API.
        /// </summary>
        public Task<string> GetSleeperTextAsync(string path, CancellationToken cancellationToken) =>
            httpClientFactory.GetTextAsync(
                SleeperHttpClient.Name,
                new Uri(path, UriKind.Relative),
                cancellationToken);

        /// <summary>
        /// Returns the answer text of the call for one league.
        /// </summary>
        public Task<string> GetSleeperLeagueTextAsync(string leagueId, CancellationToken cancellationToken) =>
            httpClientFactory.GetSleeperTextAsync($"league/{leagueId}", cancellationToken);
    }
}
