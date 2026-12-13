namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// Gets answer text from a web API, so no service repeats making the client and sending the request.
/// </summary>
public static class HttpClientFactoryExtensions
{
    extension(IHttpClientFactory httpClientFactory)
    {
        /// <summary>
        /// Returns the answer text of a GET to <paramref name="relativeUri"/>, unchanged.
        /// </summary>
        /// <param name="clientName">The name of the HTTP client, which holds the address the API starts with.</param>
        /// <param name="relativeUri">The part of the address after the address of the HTTP client.</param>
        public async Task<string> GetTextAsync(
            string clientName,
            Uri relativeUri,
            CancellationToken cancellationToken)
        {
            using var httpClient = httpClientFactory.CreateClient(clientName);

            return await httpClient.GetStringAsync(relativeUri, cancellationToken);
        }
    }
}
