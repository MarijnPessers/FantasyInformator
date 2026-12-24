using System.Text.Json;
using FantasyInformator.Service.Sleeper.Services;
using NSubstitute;
using RichardSzalay.MockHttp;

namespace FantasyInformator.Service.Sleeper.Tests;

/// <summary>
/// A stand-in for the web API, which answers each path with the answer that is set for it.
/// </summary>
internal sealed class SleeperApiStandIn : IDisposable
{
    private const string BaseUrl = "https://test.example/v1/";
    private const string JsonMediaType = "application/json";

    private readonly MockHttpMessageHandler _mockHttp = new();

    /// <summary>
    /// Makes the stand-in without any answers.
    /// </summary>
    public SleeperApiStandIn()
    {
        HttpClientFactory = Substitute.For<IHttpClientFactory>();
        _ = HttpClientFactory.CreateClient(SleeperHttpClient.Name).Returns(_ => CreateHttpClient());
    }

    /// <summary>
    /// Makes the HTTP clients that get the answers of this stand-in.
    /// </summary>
    public IHttpClientFactory HttpClientFactory { get; }

    /// <summary>
    /// Sets the answer of a path to the JSON of an object.
    /// </summary>
    public void SetAnswer(string path, object? answer) =>
        SetAnswerText(path, JsonSerializer.Serialize(answer, SleeperJson.SerializerOptions));

    /// <summary>
    /// Sets the answer of a path to a text.
    /// </summary>
    public void SetAnswerText(string path, string answerText) =>
        _ = _mockHttp.When(HttpMethod.Get, $"{BaseUrl}{path}").Respond(JsonMediaType, answerText);

    /// <inheritdoc/>
    public void Dispose() => _mockHttp.Dispose();

    /// <summary>
    /// Makes an HTTP client that gets the answers of this stand-in.
    /// </summary>
    private HttpClient CreateHttpClient()
    {
        var httpClient = _mockHttp.ToHttpClient();
        httpClient.BaseAddress = new Uri(BaseUrl);

        return httpClient;
    }
}
