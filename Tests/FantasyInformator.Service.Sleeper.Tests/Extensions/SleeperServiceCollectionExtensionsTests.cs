using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Service.Sleeper.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Service.Sleeper.Tests.Extensions;

/// <summary>
/// Tests the registration of the services and settings.
/// </summary>
[TestClass]
public class SleeperServiceCollectionExtensionsTests
{
    private const string BaseUrl = "https://test.example/v1/";
    private const string BaseUrlKey = "Sleeper:BaseUrl";

    /// <summary>
    /// Checks that each service is registered with its implementation.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IFantasyTeamService), typeof(FantasyTeamService))]
    [DataRow(typeof(ILeagueService), typeof(LeagueService))]
    [DataRow(typeof(INflService), typeof(NflService))]
    [DataRow(typeof(IPlayerService), typeof(PlayerService))]
    [DataRow(typeof(IScoringService), typeof(ScoringService))]
    public void AddSleeperServices_ShouldRegisterTheService_WhenCalled(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection();

        _ = services.AddSleeperServices();

        var descriptor = services.Single(service => service.ServiceType == serviceType);
        Assert.AreEqual(implementationType, descriptor.ImplementationType);
    }

    /// <summary>
    /// Checks that the HTTP client starts each call with the base URL in the settings.
    /// </summary>
    [TestMethod]
    public void AddSleeperServices_ShouldGiveHttpClientTheBaseUrl_WhenBaseUrlIsSet()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new(BaseUrlKey, BaseUrl)])
            .Build();
        var services = new ServiceCollection();
        _ = services.AddSleeperOptions(configuration).AddSleeperServices();
        using var serviceProvider = services.BuildServiceProvider();

        using var httpClient = serviceProvider
            .GetRequiredService<IHttpClientFactory>()
            .CreateClient(SleeperHttpClient.Name);

        Assert.AreEqual(new Uri(BaseUrl), httpClient.BaseAddress);
    }

    /// <summary>
    /// Checks that reading the settings gives a validation error when the base URL is missing.
    /// </summary>
    [TestMethod]
    public void AddSleeperOptions_ShouldGiveValidationError_WhenBaseUrlIsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        _ = services.AddSleeperOptions(configuration);
        using var serviceProvider = services.BuildServiceProvider();

        _ = Assert.ThrowsExactly<OptionsValidationException>(
            () => _ = serviceProvider.GetRequiredService<IOptions<SleeperSettings>>().Value);
    }
}
