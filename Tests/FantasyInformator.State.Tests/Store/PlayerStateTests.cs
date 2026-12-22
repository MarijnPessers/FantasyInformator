using FantasyInformator.Domain.Players;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.PlayerState;

namespace FantasyInformator.State.Tests.Store;

/// <summary>
/// Tests <see cref="PlayerState"/>.
/// </summary>
[TestClass]
public class PlayerStateTests
{
    private IPlayerLogic _playerLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in player logic that gives one player.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var players = new List<Player> { new() { ExternalId = "TestExternalId" } };
        _playerLogic = Substitute.For<IPlayerLogic>();
        _ = _playerLogic.GetAllPlayersAsync(Arg.Any<CancellationToken>()).Returns(players);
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
    /// Checks that the state has no players after players were loaded and the state was initialized.
    /// </summary>
    [TestMethod]
    public async Task Initialize_ShouldResetTheState_WhenPlayersWereLoadedAsync()
    {
        await _sender.Send(new LoadAllPlayersAction(), TestContext.CancellationToken);
        var playerState = _store.GetState<PlayerState>();

        playerState.Initialize();

        Assert.IsEmpty(playerState.Players);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(PlayerState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_playerLogic);

        return services.BuildServiceProvider();
    }
}
