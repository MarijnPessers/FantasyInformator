using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Domain.Players;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        _service = new DatabaseReadService(_contextFactory);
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
    public async Task GetAll_ShouldReturnEveryPlayer_WhenTheDatabaseHasPlayers()
    {
        await AddPlayersAsync(FirstPlayerName, SecondPlayerName, ThirdPlayerName);

        var players = await _service.GetAll<Player>(testContext.CancellationToken);

        Assert.AreSequenceEqual(
            new[] { FirstPlayerName, SecondPlayerName, ThirdPlayerName },
            players.Select(player => player.Name).Order().ToList());
    }

    /// <summary>
    /// Checks that no players are returned when the database has none.
    /// </summary>
    [TestMethod]
    public async Task GetAll_ShouldReturnNoPlayers_WhenTheDatabaseHasNone()
    {
        var players = await _service.GetAll<Player>(testContext.CancellationToken);

        Assert.IsEmpty(players);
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
}
