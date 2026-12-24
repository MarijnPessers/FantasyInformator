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
/// Tests <see cref="ImportSeasonHandler"/> by sending its action through the mediator.
/// </summary>
[TestClass]
public class ImportSeasonHandlerTests
{
    private ISeasonLogic _seasonLogic = null!;
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;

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
    }

    /// <summary>
    /// Disposes the services.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    /// <summary>
    /// Checks that the season logic is called once.
    /// </summary>
    [TestMethod]
    public async Task Handle_ShouldCallImportSeasonOnce_WhenActionIsSentAsync()
    {
        _ = _seasonLogic.ImportSeasonAsync(Arg.Any<CancellationToken>()).Returns(true);

        await _sender.Send(new ImportSeasonAction(), TestContext.CancellationToken);

        _ = await _seasonLogic.Received(1).ImportSeasonAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Returns the services that the tests use.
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
}
