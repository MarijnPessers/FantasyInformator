using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="DatabaseWriteService"/> by saving one player with one save action and checking the database.
/// </summary>
[TestClass]
public sealed class DatabaseWriteServiceTests(TestContext testContext)
{
    private static readonly DateTime MondayUtc = new(2026, 11, 16, 9, 0, 0, DateTimeKind.Utc);

    private ServiceProvider _services = null!;
    private IDbContextFactory<FantasyInformatorDbContext> _contextFactory = null!;
    private INoticeBoard _noticeBoard = null!;
    private DatabaseWriteService _service = null!;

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
        _service = new DatabaseWriteService(_contextFactory, _noticeBoard);
    }

    /// <summary>
    /// Disposes the service provider.
    /// </summary>
    [TestCleanup]
    public void Cleanup() =>
        _services.Dispose();

    /// <summary>
    /// Checks that a player with <see cref="SaveAction.Add"/> is added, with the same created and updated time.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldAddPlayer_WhenActionIsAdd()
    {
        var player = CreatePlayer(Guid.NewGuid());

        _ = await _service.SaveAll([(SaveAction.Add, player)], testContext.CancellationToken);

        var saved = await FindPlayerAsync(player.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(player.Name, saved.Name);
        Assert.AreEqual(saved.CreatedUtc, saved.UpdatedUtc);
    }

    /// <summary>
    /// Checks that a player with <see cref="SaveAction.Update"/> is updated and keeps its created time.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldUpdatePlayerAndKeepCreatedUtc_WhenActionIsUpdate()
    {
        var id = Guid.NewGuid();
        await AddPlayerAsync(id, "Old name");
        var player = CreatePlayer(id);

        _ = await _service.SaveAll([(SaveAction.Update, player)], testContext.CancellationToken);

        var saved = await FindPlayerAsync(id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(player.Name, saved.Name);
        Assert.AreEqual(MondayUtc, saved.CreatedUtc);
        Assert.IsGreaterThan(MondayUtc, saved.UpdatedUtc);
    }

    /// <summary>
    /// Checks that a player with <see cref="SaveAction.Delete"/> is removed.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldRemovePlayer_WhenActionIsDelete()
    {
        var id = Guid.NewGuid();
        await AddPlayerAsync(id, "Saquon Barkley");
        var player = CreatePlayer(id);

        _ = await _service.SaveAll([(SaveAction.Delete, player)], testContext.CancellationToken);

        Assert.IsNull(await FindPlayerAsync(id));
    }

    /// <summary>
    /// Checks that a player with <see cref="SaveAction.Add"/> whose external id is in the database updates that player
    /// instead of adding one.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldUpdateDatabaseEntry_WhenAddedPlayerHasExternalIdInDatabase()
    {
        var databaseId = Guid.NewGuid();
        await AddPlayerAsync(databaseId, "Old name");
        var player = CreatePlayer(Guid.Empty);

        _ = await _service.SaveAll([(SaveAction.Add, player)], testContext.CancellationToken);

        var saved = await FindPlayerAsync(databaseId);
        Assert.IsNotNull(saved);
        Assert.AreEqual(player.Name, saved.Name);
        Assert.AreEqual(MondayUtc, saved.CreatedUtc);
        Assert.AreEqual(1, await CountPlayersAsync());
    }

    /// <summary>
    /// Checks that a player with <see cref="SaveAction.Skip"/> is not saved.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldSkipPlayer_WhenActionIsSkip()
    {
        var player = CreatePlayer(Guid.NewGuid());

        _ = await _service.SaveAll([(SaveAction.Skip, player)], testContext.CancellationToken);

        Assert.IsNull(await FindPlayerAsync(player.Id));
    }

    /// <summary>
    /// Checks that a finished save gives true.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldReturnTrue_WhenTheSaveEnds()
    {
        var player = CreatePlayer(Guid.NewGuid());

        var result = await _service.SaveAll([(SaveAction.Add, player)], testContext.CancellationToken);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Checks that a timeout or cancel gives false and pins one warning.
    /// </summary>
    [TestMethod]
    public async Task SaveAll_ShouldReturnFalseAndPinWarning_WhenTheSaveIsCancelled()
    {
        var service = new DatabaseWriteService(new CancellingContextFactory(), _noticeBoard);
        var player = CreatePlayer(Guid.NewGuid());

        var result = await service.SaveAll([(SaveAction.Add, player)], testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    private static PlayerDb CreatePlayer(Guid id) =>
        new()
        {
            Id = id,
            ExternalId = "1234",
            Name = "Saquon Barkley",
        };

    // Adds the player straight into the database, created and updated on Monday.
    private async Task AddPlayerAsync(Guid id, string name)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);

        _ = context.Players.Add(new PlayerDb
        {
            Id = id,
            ExternalId = "1234",
            Name = name,
            CreatedUtc = MondayUtc,
            UpdatedUtc = MondayUtc,
        });

        _ = await context.SaveChangesAsync(testContext.CancellationToken);
    }

    private async Task<int> CountPlayersAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);

        return await context.Players.CountAsync(testContext.CancellationToken);
    }

    private async Task<PlayerDb?> FindPlayerAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);

        return await context.Players
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, testContext.CancellationToken);
    }

    private sealed class CancellingContextFactory : IDbContextFactory<FantasyInformatorDbContext>
    {
        public FantasyInformatorDbContext CreateDbContext() =>
            throw new NotSupportedException();

        public Task<FantasyInformatorDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new OperationCanceledException();
    }
}
