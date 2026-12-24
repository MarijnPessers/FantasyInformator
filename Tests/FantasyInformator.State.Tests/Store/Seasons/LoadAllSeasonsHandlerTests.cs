using FantasyInformator.Domain.Nfl;
using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.SeasonState;

namespace FantasyInformator.State.Tests.Store.Seasons;

/// <summary>
/// Tests <see cref="LoadAllSeasonsHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class LoadAllSeasonsHandlerTests
{
    private ISeasonLogic _seasonLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in season logic.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _seasonLogic = Substitute.For<ISeasonLogic>();
        _serviceProvider = CreateServices();
        _sender = _serviceProvider.GetRequiredService<ISender<ClientPipeline>>();
        _store = _serviceProvider.GetRequiredService<IStore>();
    }

    /// <summary>
    /// Disposes the services.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    /// <summary>
    /// Checks that the state holds the year of every season.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldHoldTheYearOfEverySeason_WhenLogicReturnsSeasonsAsync()
    {
        _ = _seasonLogic.GetAllSeasonsAsync(Arg.Any<CancellationToken>()).Returns(CreateSeasons());

        await _sender.Send(new LoadAllSeasonsAction(), TestContext.CancellationToken);

        Assert.AreSequenceEqual([2001, 2002, 2003], _store.GetState<SeasonState>().AllSeasons);
    }

    /// <summary>
    /// Checks that the years already held stay when the season logic returns null.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldKeepTheYears_WhenLogicReturnsNullAsync()
    {
        _ = _seasonLogic.GetAllSeasonsAsync(Arg.Any<CancellationToken>())
            .Returns(CreateSeasons(), (List<Season>?)null);

        await _sender.Send(new LoadAllSeasonsAction(), TestContext.CancellationToken);
        await _sender.Send(new LoadAllSeasonsAction(), TestContext.CancellationToken);

        Assert.AreSequenceEqual([2001, 2002, 2003], _store.GetState<SeasonState>().AllSeasons);
    }

    /// <summary>
    /// Makes the services that the action needs.
    /// </summary>
    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(SeasonState).Assembly];

            // Skips the state copy before each action, as in the application.
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_seasonLogic);

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Makes three seasons with their years.
    /// </summary>
    private static List<Season> CreateSeasons() =>
        [new() { Year = 2001 }, new() { Year = 2002 }, new() { Year = 2003 }];
}
