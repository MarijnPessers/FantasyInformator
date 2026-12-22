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

namespace FantasyInformator.State.Tests.Store;

/// <summary>
/// Tests <see cref="OwnerState"/>.
/// </summary>
[TestClass]
public class OwnerStateTests
{
    private const string SleeperUsername = "TestUsername";

    private IOwnerLogic _ownerLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the services, with a stand-in owner logic that gives one owner who has the Sleeper username.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var owners = new List<Owner> { new() { ExternalId = "TestExternalId", Name = SleeperUsername } };
        _ownerLogic = Substitute.For<IOwnerLogic>();
        _ = _ownerLogic.GetAllOwnersAsync(Arg.Any<CancellationToken>()).Returns(owners);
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
    /// Checks that the state has no owners and no focus owner after owners were loaded and the state was initialized.
    /// </summary>
    [TestMethod]
    public async Task Initialize_ShouldResetTheState_WhenOwnersWereLoadedAsync()
    {
        await _sender.Send(new LoadAllOwnersAction(), TestContext.CancellationToken);
        var ownerState = _store.GetState<OwnerState>();

        ownerState.Initialize();

        Assert.IsEmpty(ownerState.Owners);
        Assert.IsNull(ownerState.FocusOwner);
    }

    private ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(OwnerState).Assembly];
            x.UseStateTransactionBehavior = false;
        });
        _ = services.AddTimeWarpStateBlazor();
        _ = services.AddScoped<StateLocks>();
        _ = services.AddSingleton(_ownerLogic);
        _ = services.AddSingleton(Options.Create(new SharedSettings { SleeperUsername = SleeperUsername }));

        return services.BuildServiceProvider();
    }
}
