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
/// Tests <see cref="ChangeYearHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class ChangeYearHandlerTests
{
    private ISeasonLogic _seasonLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services and loads three seasons into the state.
    /// </summary>
    [TestInitialize]
    public async Task Initialize()
    {
        _seasonLogic = Substitute.For<ISeasonLogic>();
        _ = _seasonLogic.GetAllSeasonsAsync(Arg.Any<CancellationToken>()).Returns(CreateSeasons());
        _serviceProvider = CreateServices();
        _sender = _serviceProvider.GetRequiredService<ISender<ClientPipeline>>();
        _store = _serviceProvider.GetRequiredService<IStore>();

        await _sender.Send(new LoadAllSeasonsAction(), TestContext.CancellationToken);
    }

    /// <summary>
    /// Disposes the services.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    /// <summary>
    /// Checks that the state holds the picked year, and that the current week stays.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldChangeOnlyTheYear_WhenAnotherYearIsPickedAsync()
    {
        await _sender.Send(new ChangeYearAction(2002), TestContext.CancellationToken);

        Assert.AreEqual(2002, _store.GetState<SeasonState>().Year);
        Assert.AreEqual(3, _store.GetState<SeasonState>().CurrentWeek);
    }

    /// <summary>
    /// Checks that the week of the picked year is the current week for the biggest year, and 18 for another year.
    /// </summary>
    [TestMethod]
    [DataRow(2003, 3)]
    [DataRow(2002, 18)]
    [DataRow(2001, 18)]
    public async Task CurrentWeekOfYear_ShouldFollowThePickedYear_WhenAYearIsPickedAsync(int year, int expectedWeek)
    {
        await _sender.Send(new ChangeYearAction(year), TestContext.CancellationToken);

        Assert.AreEqual(expectedWeek, _store.GetState<SeasonState>().CurrentWeekOfYear);
    }

    /// <summary>
    /// Makes the services that the actions need.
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
    /// Makes three seasons with their years and weeks.
    /// </summary>
    private static List<Season> CreateSeasons() =>
    [
        new() { Year = 2001, CurrentWeek = 1 },
        new() { Year = 2002, CurrentWeek = 2 },
        new() { Year = 2003, CurrentWeek = 3 },
    ];
}
