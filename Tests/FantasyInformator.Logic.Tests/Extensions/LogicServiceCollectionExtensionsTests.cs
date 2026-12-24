using AutoFixture;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Logic.Extensions;
using FantasyInformator.Logic.LimitedCalls;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.Logic.Tests.Extensions;

/// <summary>
/// Tests <see cref="LogicServiceCollectionExtensions"/>.
/// </summary>
[TestClass]
public sealed class LogicServiceCollectionExtensionsTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private ImportedData<Season> _importedSeasons = null!;
    private INflService _nflService = null!;
    private ServiceCollection _services = null!;

    /// <summary>
    /// Makes an empty service collection and a stand-in NFL service that returns imported data of one season.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var fixture = new Fixture();
        _importedSeasons = new ImportedData<Season>(
            [new Season { Year = 2002, CurrentWeek = 2 }],
            fixture.Create<DateTime>(),
            CallerName);
        _nflService = Substitute.For<INflService>();
        _ = _nflService.GetStateAsync(testContext.CancellationToken).Returns(_importedSeasons);
        _services = new ServiceCollection();
    }

    /// <summary>
    /// Checks that a service registered with its class is wrapped in a proxy.
    /// </summary>
    [TestMethod]
    public void AddLogicServices_ShouldWrapTheServiceInAProxy_WhenItsClassIsRegistered()
    {
        using var serviceProvider = CreateServiceProvider();

        var nflService = serviceProvider.GetRequiredService<INflService>();

        _ = Assert.IsInstanceOfType<LimitedCallProxy>(nflService);
    }

    /// <summary>
    /// Checks that a service registered as an object is wrapped in a proxy that returns the data of that object.
    /// </summary>
    [TestMethod]
    public async Task AddLogicServices_ShouldWrapTheServiceInAProxy_WhenAnObjectIsRegistered()
    {
        _ = _services.AddSingleton(_nflService);
        await using var serviceProvider = CreateServiceProvider();

        var nflService = GetFirstNflService(serviceProvider);
        var result = await nflService.GetStateAsync(testContext.CancellationToken);

        _ = Assert.IsInstanceOfType<LimitedCallProxy>(nflService);
        Assert.AreEqual(_importedSeasons, result);
    }

    /// <summary>
    /// Checks that a service registered with a factory is wrapped in a proxy that returns the data of the service the
    /// factory makes.
    /// </summary>
    [TestMethod]
    public async Task AddLogicServices_ShouldWrapTheServiceInAProxy_WhenAFactoryIsRegistered()
    {
        _ = _services.AddScoped(_ => _nflService);
        await using var serviceProvider = CreateServiceProvider();

        var nflService = GetFirstNflService(serviceProvider);
        var result = await nflService.GetStateAsync(testContext.CancellationToken);

        _ = Assert.IsInstanceOfType<LimitedCallProxy>(nflService);
        Assert.AreEqual(_importedSeasons, result);
    }

    /// <summary>
    /// Registers the Logic services, with stand-ins for the notice board and the last API call service.
    /// </summary>
    private ServiceProvider CreateServiceProvider()
    {
        _ = _services.AddLogicServices(new ConfigurationBuilder().Build());
        _ = _services.AddSingleton(Substitute.For<INoticeBoard>());
        _ = _services.AddSingleton(Substitute.For<ILastApiCallService>());

        return _services.BuildServiceProvider();
    }

    /// <summary>
    /// Returns the NFL service that was registered first, so before the one AddLogicServices registers.
    /// </summary>
    private static INflService GetFirstNflService(ServiceProvider serviceProvider) =>
        serviceProvider.GetServices<INflService>().First();
}
