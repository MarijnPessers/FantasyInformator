using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="DatabaseReadService"/> by reading players from an in-memory database.
/// </summary>
[TestClass]
public sealed class DatabaseReadServiceTests(TestContext testContext)
{
    private const string FirstPlayerName = "TestFirstPlayer";
    private const string SecondPlayerName = "TestSecondPlayer";
    private const string ThirdPlayerName = "TestThirdPlayer";

    private ServiceProvider _services = null!;
    private IDbContextFactory<FantasyInformatorDbContext> _contextFactory = null!;
    private INoticeBoard _noticeBoard = null!;
    private DatabaseReadService _service = null!;

    /// <summary>
    /// Makes a new in-memory database for each test, so the tests never see each other's players.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var databaseName = Guid.NewGuid().ToString();

        _services = new ServiceCollection()
            .AddDbContextFactory<FantasyInformatorDbContext>(options => options.UseInMemoryDatabase(databaseName))
            .BuildServiceProvider();
        _contextFactory = _services.GetRequiredService<IDbContextFactory<FantasyInformatorDbContext>>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new DatabaseReadService(_contextFactory, _noticeBoard);
    }

    /// <summary>
    /// Disposes the service provider.
    /// </summary>
    [TestCleanup]
    public void Cleanup() =>
        _services.Dispose();

    /// <summary>
    /// Checks that every player in the database is returned.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnEveryPlayer_WhenTheDatabaseHasPlayers()
    {
        await AddPlayersAsync(FirstPlayerName, SecondPlayerName, ThirdPlayerName);

        var players = await _service.GetAllAsync<PlayerDb>(testContext.CancellationToken);

        Assert.IsNotNull(players);
        Assert.AreSequenceEqual(
            [FirstPlayerName, SecondPlayerName, ThirdPlayerName],
            players.Select(player => player.Name).Order().ToList());
    }

    /// <summary>
    /// Checks that no players are returned when the database has none.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnNoPlayers_WhenTheDatabaseHasNone()
    {
        var players = await _service.GetAllAsync<PlayerDb>(testContext.CancellationToken);

        Assert.IsNotNull(players);
        Assert.IsEmpty(players);
    }

    /// <summary>
    /// Checks that a timeout or cancel gives null and pins one warning.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnNullAndPinWarning_WhenTheReadIsCancelled()
    {
        var service = new DatabaseReadService(new CancellingContextFactory(), _noticeBoard);

        var players = await service.GetAllAsync<PlayerDb>(testContext.CancellationToken);

        Assert.IsNull(players);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    private async Task AddPlayersAsync(params string[] names)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);

        context.Players.AddRange(names.Select(name => new PlayerDb
        {
            Id = Guid.NewGuid(),
            ExternalId = $"{name}ExternalId",
            Name = name,
        }));

        _ = await context.SaveChangesAsync(testContext.CancellationToken);
    }

    private sealed class CancellingContextFactory : IDbContextFactory<FantasyInformatorDbContext>
    {
        public FantasyInformatorDbContext CreateDbContext() =>
            throw new NotSupportedException();

        public Task<FantasyInformatorDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new OperationCanceledException();
    }
}
