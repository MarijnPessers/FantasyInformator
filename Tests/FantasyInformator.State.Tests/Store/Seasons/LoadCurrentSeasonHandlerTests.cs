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
/// Tests <see cref="LoadCurrentSeasonHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class LoadCurrentSeasonHandlerTests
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
    /// Checks that the state holds the saved season, and that nothing is imported.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldHoldTheSeasonWithoutImporting_WhenASeasonIsSavedAsync()
    {
        _ = _seasonLogic.GetCurrentSeasonAsync(Arg.Any<CancellationToken>()).Returns(CreateSeason());

        await _sender.Send(new LoadCurrentSeasonAction(), TestContext.CancellationToken);

        Assert.AreEqual(2001, _store.GetState<SeasonState>().Year);
        Assert.AreEqual(1, _store.GetState<SeasonState>().CurrentWeek);
        _ = await _seasonLogic.DidNotReceive().ImportSeasonAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the state holds the imported season when no season was saved.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldHoldTheImportedSeason_WhenNoSeasonIsSavedAsync()
    {
        _ = _seasonLogic.GetCurrentSeasonAsync(Arg.Any<CancellationToken>()).Returns(null, CreateSeason());
        _ = _seasonLogic.ImportSeasonAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new LoadCurrentSeasonAction(), TestContext.CancellationToken);

        Assert.AreEqual(2001, _store.GetState<SeasonState>().Year);
        Assert.AreEqual(1, _store.GetState<SeasonState>().CurrentWeek);
    }

    /// <summary>
    /// Checks that the state holds no season when none was saved and the import fails.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldHoldNoSeason_WhenTheImportFailsAsync()
    {
        _ = _seasonLogic.GetCurrentSeasonAsync(Arg.Any<CancellationToken>()).Returns((Season?)null);
        _ = _seasonLogic.ImportSeasonAsync(Arg.Any<CancellationToken>()).Returns(false);

        await _sender.Send(new LoadCurrentSeasonAction(), TestContext.CancellationToken);

        Assert.IsNull(_store.GetState<SeasonState>().Year);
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
    /// Makes a season with its week.
    /// </summary>
    private static Season CreateSeason() =>
        new() { Year = 2001, CurrentWeek = 1 };
}
