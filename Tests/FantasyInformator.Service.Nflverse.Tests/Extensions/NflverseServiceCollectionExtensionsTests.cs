using FantasyInformator.Service.Nflverse.Extensions;
using FantasyInformator.Service.Nflverse.Services;
using FantasyInformator.Service.Nflverse.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Service.Nflverse.Tests.Extensions;

/// <summary>
/// Tests the registration of the services and settings.
/// </summary>
[TestClass]
public class NflverseServiceCollectionExtensionsTests
{
    private const string BaseUrl = "https://test.example/data/";
    private const string BaseUrlKey = "Nflverse:BaseUrl";

    /// <summary>
    /// Checks that the HTTP client starts each call with the base URL in the settings.
    /// </summary>
    [TestMethod]
    public void AddNflverseServices_ShouldGiveHttpClientTheBaseUrl_WhenBaseUrlIsSet()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new(BaseUrlKey, BaseUrl)])
            .Build();
        var services = new ServiceCollection();
        _ = services.AddNflverseOptions(configuration).AddNflverseServices();
        using var serviceProvider = services.BuildServiceProvider();

        using var httpClient = serviceProvider
            .GetRequiredService<IHttpClientFactory>()
            .CreateClient(NflverseHttpClient.Name);

        Assert.AreEqual(new Uri(BaseUrl), httpClient.BaseAddress);
    }

    /// <summary>
    /// Checks that reading the settings gives a validation error when the base URL is missing.
    /// </summary>
    [TestMethod]
    public void AddNflverseOptions_ShouldGiveValidationError_WhenBaseUrlIsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        _ = services.AddNflverseOptions(configuration);
        using var serviceProvider = services.BuildServiceProvider();

        _ = Assert.ThrowsExactly<OptionsValidationException>(
            () => _ = serviceProvider.GetRequiredService<IOptions<NflverseSettings>>().Value);
    }
}
