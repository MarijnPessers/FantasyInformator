using System.Text.Json;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// Gets JSON from a web API, so no service repeats making the client, sending the request and reading the answer.
/// </summary>
public static class HttpClientFactoryExtensions
{
    extension(IHttpClientFactory httpClientFactory)
    {
        /// <summary>
        /// Sends a GET to <paramref name="relativeUri"/> with the HTTP client named <paramref name="clientName"/>, and
        /// returns the JSON of the answer read as <typeparamref name="T"/>.
        /// </summary>
        /// <param name="clientName">The name of the HTTP client, which holds the address the API starts with.</param>
        /// <param name="relativeUri">The part of the address after the address of the HTTP client.</param>
        /// <param name="options">How the JSON is read.</param>
        public async Task<T?> GetJsonAsync<T>(
            string clientName,
            Uri relativeUri,
            JsonSerializerOptions options,
            CancellationToken cancellationToken)
        {
            using var httpClient = httpClientFactory.CreateClient(clientName);

            return await httpClient.GetFromJsonAsync<T>(relativeUri, options, cancellationToken);
        }
    }
}
