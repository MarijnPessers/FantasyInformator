using System.Net;
using FantasyInformator.Shared.ExternalData;
using NSubstitute;
using RichardSzalay.MockHttp;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="HttpClientFactoryExtensions"/>.
/// </summary>
[TestClass]
public sealed class HttpClientFactoryExtensionsTests(TestContext testContext)
{
    private const string ClientName = "TestClientName";
    private const string BaseAddress = "https://test.example/api/";
    private const string RelativeAddress = "test-texts";
    private const string AnswerText = /*lang=json,strict*/ """{ "TestField":  "TestValue" }""";

    private MockHttpMessageHandler _mockHttp = null!;
    private IHttpClientFactory _httpClientFactory = null!;

    /// <summary>
    /// Makes a stand-in for the HTTP client factory, which gives a client that sends nothing over the network.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _mockHttp = new MockHttpMessageHandler();
        var httpClient = _mockHttp.ToHttpClient();
        httpClient.BaseAddress = new Uri(BaseAddress);
        _httpClientFactory = Substitute.For<IHttpClientFactory>();
        _ = _httpClientFactory.CreateClient(ClientName).Returns(httpClient);
    }

    /// <summary>
    /// Disposes the stand-in for the web calls.
    /// </summary>
    [TestCleanup]
    public void Cleanup() => _mockHttp.Dispose();

    /// <summary>
    /// Checks that the answer text of the full address is returned unchanged.
    /// </summary>
    [TestMethod]
    public async Task GetTextAsync_ShouldReturnAnswerTextUnchanged_WhenTheCallWorks()
    {
        _ = _mockHttp.When($"{BaseAddress}{RelativeAddress}").Respond("application/json", AnswerText);

        var text = await _httpClientFactory.GetTextAsync(
            ClientName,
            new Uri(RelativeAddress, UriKind.Relative),
            testContext.CancellationToken);

        Assert.AreEqual(AnswerText, text);
    }

    /// <summary>
    /// Checks that an <see cref="HttpRequestException"/> with the status code is thrown when the answer is an error.
    /// </summary>
    [TestMethod]
    public async Task GetTextAsync_ShouldThrowHttpRequestExceptionWithStatusCode_WhenTheAnswerIsAnError()
    {
        _ = _mockHttp.When($"{BaseAddress}{RelativeAddress}").Respond(HttpStatusCode.NotFound);

        var exception = await Assert.ThrowsExactlyAsync<HttpRequestException>(
            () => _httpClientFactory.GetTextAsync(
                ClientName,
                new Uri(RelativeAddress, UriKind.Relative),
                testContext.CancellationToken));

        Assert.AreEqual(HttpStatusCode.NotFound, exception.StatusCode);
    }
}
