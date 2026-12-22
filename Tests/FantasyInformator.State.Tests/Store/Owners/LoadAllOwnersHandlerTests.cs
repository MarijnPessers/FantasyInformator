using AutoFixture;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Logic.Services.FantasyTeams;
using FantasyInformator.Shared.Settings;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;
using static FantasyInformator.State.Store.OwnerState;

namespace FantasyInformator.State.Tests.Store.Owners;

/// <summary>
/// Tests <see cref="LoadAllOwnersHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class LoadAllOwnersHandlerTests
{
    private const string SleeperUsername = "GoudaCheesewizz";

    private Fixture _fixture = null!;
    private IOwnerLogic _ownerLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the Fixture and the services, with a stand-in owner logic.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _ownerLogic = Substitute.For<IOwnerLogic>();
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
    /// Checks that a second load replaces the owners of the first load.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldOverrideTheOwners_WhenCalledAgainAsync()
    {
        var oldOwners = CreateOwners();
        var newOwners = CreateOwners();
        _ = _ownerLogic.GetAllOwnersAsync(Arg.Any<CancellationToken>()).Returns(oldOwners, newOwners);

        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);
        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);

        Assert.AreSequenceEqual(
            newOwners.Select(owner => owner.ExternalId).ToList(),
            [.. _store.GetState<OwnerState>().Owners.Select(owner => owner.ExternalId)]);
    }

    /// <summary>
    /// Checks that the owners already held stay when the owner logic returns null.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldKeepTheOwners_WhenLogicReturnsNullAsync()
    {
        var oldOwners = CreateOwners();
        _ = _ownerLogic.GetAllOwnersAsync(Arg.Any<CancellationToken>()).Returns(oldOwners, (List<Owner>?)null);

        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);
        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);

        Assert.AreSequenceEqual(
            oldOwners.Select(owner => owner.ExternalId).ToList(),
            [.. _store.GetState<OwnerState>().Owners.Select(owner => owner.ExternalId)]);
    }

    /// <summary>
    /// Checks that the owner named GoudaCheesewizz, the Sleeper username in the settings, becomes the focus owner.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldSetTheFocusOwner_WhenAnOwnerHasTheSleeperUsernameAsync()
    {
        var owners = CreateOwners();
        owners[1].Name = SleeperUsername;
        _ = _ownerLogic.GetAllOwnersAsync(Arg.Any<CancellationToken>()).Returns(owners);

        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);

        Assert.AreSame(owners[1], _store.GetState<OwnerState>().FocusOwner);
    }

    /// <summary>
    /// Checks that there is no focus owner when no owner has the Sleeper username.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldLeaveTheFocusOwnerEmpty_WhenNoOwnerHasTheSleeperUsernameAsync()
    {
        _ = _ownerLogic.GetAllOwnersAsync(Arg.Any<CancellationToken>()).Returns(CreateOwners());

        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);

        Assert.IsNull(_store.GetState<OwnerState>().FocusOwner);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(OwnerState).Assembly];

            // Skips the state copy before each action, as in the application.
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_ownerLogic);
        _ = services.AddSingleton(Options.Create(new SharedSettings { SleeperUsername = SleeperUsername }));

        return services.BuildServiceProvider();
    }

    private List<Owner> CreateOwners() =>
    [
        new() { ExternalId = _fixture.Create<string>() },
        new() { ExternalId = _fixture.Create<string>() },
        new() { ExternalId = _fixture.Create<string>() },
    ];
}
