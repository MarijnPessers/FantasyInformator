using AutoFixture;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.PlayerState;
using AppPlayer = FantasyInformator.Domain.Players;

namespace FantasyInformator.State.Tests.Store.Players;

/// <summary>
/// Tests <see cref="ImportAllPlayersHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class ImportAllPlayersHandlerTests
{
    private Fixture _fixture = null!;
    private IPlayerLogic _playerLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the Fixture and the services, with a stand-in player logic.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _playerLogic = Substitute.For<IPlayerLogic>();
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
    /// Checks that the player logic is called once.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldCallImportAllPlayersOnce_WhenActionIsSentAsync()
    {
        _ = _playerLogic.ImportAllPlayersAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new ImportAllPlayersAction(), TestContext.CancellationToken);

        _ = await _playerLogic.Received(1).ImportAllPlayersAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the players already held stay when the player logic returns false.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldKeepThePlayers_WhenLogicReturnsFalseAsync()
    {
        var oldPlayers = CreatePlayers();
        _ = _playerLogic.GetAllPlayersAsync(Arg.Any<CancellationToken>()).Returns(oldPlayers);
        _ = _playerLogic.ImportAllPlayersAsync(Arg.Any<CancellationToken>()).Returns(false);
        await _sender.Send(new LoadAllPlayersAction(), TestContext.CancellationToken);

        await _sender.Send(new ImportAllPlayersAction(), TestContext.CancellationToken);

        Assert.AreSequenceEqual(
            oldPlayers.Select(player => player.ExternalId).ToList(),
            [.. _store.GetState<PlayerState>().Players.Select(player => player.ExternalId)]);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(PlayerState).Assembly];

            // Skips the state copy before each action, as in the application.
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_playerLogic);

        return services.BuildServiceProvider();
    }

    private List<AppPlayer.Player> CreatePlayers() =>
    [
        new() { ExternalId = _fixture.Create<string>() },
        new() { ExternalId = _fixture.Create<string>() },
        new() { ExternalId = _fixture.Create<string>() },
    ];
}
