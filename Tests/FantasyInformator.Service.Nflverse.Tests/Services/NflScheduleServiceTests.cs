using AutoFixture;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Nflverse.Services;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Service.Nflverse.Tests.Services;

/// <summary>
/// Tests the NFL schedule service.
/// </summary>
[TestClass]
public class NflScheduleServiceTests
{
    private const int Season = 2025;

    private Fixture _fixture = null!;
    private ImportedData<Game> _schedule = null!;
    private NflScheduleServiceStandIn _service = null!;

    /// <summary>
    /// Makes the Fixture, a schedule of three games and the stand-in that returns it.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _schedule = new ImportedData<Game>(
            [CreateGame(), CreateGame(), CreateGame()],
            _fixture.Create<DateTime>(),
            _fixture.Create<string>());
        _service = new NflScheduleServiceStandIn(_schedule);
    }

    /// <summary>
    /// Checks that the schedule of the given season is returned without a cancellation token.
    /// </summary>
    [TestMethod]
    public async Task GetScheduleAsync_ShouldReturnSchedule_WhenNoCancellationTokenIsGiven()
    {
        Func<int, Task<ImportedData<Game>?>> getSchedule = ((INflScheduleService)_service).GetScheduleAsync;

        var result = await getSchedule(Season);

        Assert.AreSame(_schedule, result);
        Assert.AreEqual(Season, _service.RequestedSeason);
    }

    /// <summary>
    /// Makes a game with a made-up week.
    /// </summary>
    private Game CreateGame() =>
        new() { Week = _fixture.Create<int>() };

    /// <summary>
    /// A schedule service that returns the given schedule and keeps the requested season.
    /// </summary>
    private sealed class NflScheduleServiceStandIn(ImportedData<Game> schedule) : INflScheduleService
    {
        public int RequestedSeason { get; private set; }

        /// <inheritdoc/>
        public Task<ImportedData<Game>?> GetScheduleAsync(int season, CancellationToken cancellationToken)
        {
            RequestedSeason = season;

            return Task.FromResult<ImportedData<Game>?>(schedule);
        }
    }
}
