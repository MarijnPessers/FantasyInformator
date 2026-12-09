using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Service.Sleeper.Extensions;

/// <summary>
/// Gets JSON from the Sleeper API.
/// </summary>
public static class SleeperHttpClientFactoryExtensions
{
    extension(IHttpClientFactory httpClientFactory)
    {
        /// <summary>
        /// Sends a GET to <paramref name="path"/>, such as <c>players/nfl</c>, on the Sleeper API, and returns the JSON
        /// of the answer read as <typeparamref name="T"/>.
        /// </summary>
        public Task<T?> GetSleeperJsonAsync<T>(string path, CancellationToken cancellationToken) =>
            httpClientFactory.GetJsonAsync<T>(
                SleeperHttpClient.Name,
                new Uri(path, UriKind.Relative),
                SleeperJson.SerializerOptions,
                cancellationToken);
    }
}
