using FantasyInformator.Shared.Notices;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.State;
using static FantasyInformator.State.Store.NoticeState;

namespace FantasyInformator.State.Tests.Store.Notices;

[TestClass]
public class PinNoticeHandlerTests
{
    private ServiceProvider _serviceProvider = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void Initialize()
    {
        _serviceProvider = CreateServices();
        _sender = _serviceProvider.GetRequiredService<ISender<ClientPipeline>>();
        _store = _serviceProvider.GetRequiredService<IStore>();
    }

    [TestCleanup]
    public async Task Cleanup() =>
        await _serviceProvider.DisposeAsync();

    [TestMethod]
    public async Task Handle_ShouldAddTheNoticeAfterTheEarlierOnes_WhenNoticesWerePinnedBeforeAsync()
    {
        var firstNotice = new Notice(NoticeLevel.Information, "Players", "Players loaded.", false, null);
        var secondNotice = new Notice(NoticeLevel.Error, "Database", "Saving failed.", true, null);
        await _sender.Send(new PinNoticeAction(firstNotice), TestContext.CancellationToken);

        await _sender.Send(new PinNoticeAction(secondNotice), TestContext.CancellationToken);

        Assert.AreSequenceEqual([firstNotice, secondNotice], _store.GetState<NoticeState>().Notices);
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddGeneratedMediator<ClientPipeline>();
        _ = services.AddTimeWarpState(x =>
        {
            x.Assemblies = [typeof(NoticeState).Assembly];
            x.UseStateTransactionBehavior = false;
        });

        return services.BuildServiceProvider();
    }
}
