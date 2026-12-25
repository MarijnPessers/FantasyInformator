using System.Data.Common;
using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Administration;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services.Administration;

/// <summary>
/// Tests <see cref="LastApiCallService"/> with a database that has a record, has none, or gives an error.
/// </summary>
[TestClass]
public sealed class LastApiCallServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private const string LeagueInstanceExternalId = "TestLeagueInstance";

    private static readonly DateTime MondayUtc = new(2026, 11, 16, 9, 0, 0, DateTimeKind.Utc);

    private ServiceProvider _services = null!;
    private IDbContextFactory<FantasyInformatorDbContext> _contextFactory = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private IApiCallerNames _apiCallerNames = null!;
    private INoticeBoard _noticeBoard = null!;

    /// <summary>
    /// Makes a new in-memory database for each test, and stand-ins for the other services.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var databaseName = Guid.NewGuid().ToString();

        _services = new ServiceCollection()
            .AddDbContextFactory<FantasyInformatorDbContext>(options => options.UseInMemoryDatabase(databaseName))
            .BuildServiceProvider();
        _contextFactory = _services.GetRequiredService<IDbContextFactory<FantasyInformatorDbContext>>();
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _ = _limitedCallRegister.SetLastCallTimeAsync(default!, default!, default, default).ReturnsForAnyArgs(true);
        _apiCallerNames = Substitute.For<IApiCallerNames>();
        _ = _apiCallerNames.FindAllCallerNames().Returns([CallerName]);
        _noticeBoard = Substitute.For<INoticeBoard>();
    }

    /// <summary>
    /// Disposes the service provider.
    /// </summary>
    [TestCleanup]
    public void Cleanup() =>
        _services.Dispose();

    /// <summary>
    /// Checks that the time of the saved record goes into the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldSetTheSavedTime_WhenTheCallerNameHasARecord()
    {
        await AddLastApiCallAsync(MondayUtc);
        var service = CreateService(_contextFactory);

        _ = await service.LoadAsync(CallerName, testContext.CancellationToken);

        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            string.Empty,
            MondayUtc,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the time of the given league goes into the limited-call register, not the time without a league.
    /// </summary>
    [TestMethod]
    public async Task LoadAsync_ShouldSetTheTimeOfTheLeague_WhenALeagueIsGiven()
    {
        await AddLastApiCallAsync(MondayUtc.AddDays(-1));
        await AddLastApiCallAsync(MondayUtc, LeagueInstanceExternalId);
        var service = CreateService(_contextFactory);

        var result = await service.LoadAsync(CallerName, LeagueInstanceExternalId, testContext.CancellationToken);

        Assert.IsTrue(result);
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            MondayUtc,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the time one year ago goes into the limited-call register when the given league has no record.
    /// </summary>
    [TestMethod]
    public async Task LoadAsync_ShouldSetTheTimeOneYearAgo_WhenTheLeagueHasNoRecord()
    {
        await AddLastApiCallAsync(MondayUtc);
        var service = CreateService(_contextFactory);
        var beforeUtc = DateTime.UtcNow;

        _ = await service.LoadAsync(CallerName, LeagueInstanceExternalId, testContext.CancellationToken);

        var afterUtc = DateTime.UtcNow;
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            Arg.Is<DateTime>(lastCallUtc =>
                lastCallUtc >= beforeUtc.AddYears(-1) && lastCallUtc <= afterUtc.AddYears(-1)),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the time one year ago goes into the limited-call register when the caller name has no record.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldSetTheTimeOneYearAgo_WhenTheCallerNameHasNoRecord()
    {
        var service = CreateService(_contextFactory);
        var beforeUtc = DateTime.UtcNow;

        _ = await service.LoadAsync(CallerName, testContext.CancellationToken);

        var afterUtc = DateTime.UtcNow;
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            string.Empty,
            Arg.Is<DateTime>(lastCallUtc =>
                lastCallUtc >= beforeUtc.AddYears(-1) && lastCallUtc <= afterUtc.AddYears(-1)),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the last-call time of a league instance doesn't go into the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task LoadAsync_ShouldIgnoreTheTimeOfALeagueInstance_WhenTheCallerNameHasOne()
    {
        await AddLastApiCallAsync(MondayUtc, LeagueInstanceExternalId);
        var service = CreateService(_contextFactory);

        _ = await service.LoadAsync(CallerName, testContext.CancellationToken);

        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            string.Empty,
            Arg.Is<DateTime>(lastCallUtc => lastCallUtc != MondayUtc),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that a loaded last-call time gives true.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldReturnTrue_WhenTheDatabaseAnswers()
    {
        var service = CreateService(_contextFactory);

        var result = await service.LoadAsync(CallerName, testContext.CancellationToken);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Checks that an error from the database pins one critical notice.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldPinACriticalNotice_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(new ThrowingContextFactory());

        _ = await service.LoadAsync(CallerName, testContext.CancellationToken);

        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Critical));
    }

    /// <summary>
    /// Checks that an error from the database gives false.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldReturnFalse_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(new ThrowingContextFactory());

        var result = await service.LoadAsync(CallerName, testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that an error from the database puts no time into the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldSetNoTime_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(new ThrowingContextFactory());

        _ = await service.LoadAsync(CallerName, testContext.CancellationToken);

        _ = await _limitedCallRegister.DidNotReceiveWithAnyArgs().SetLastCallTimeAsync(default!, default!, default, default);
    }

    /// <summary>
    /// Checks that a timeout or cancel gives false and pins one warning.
    /// </summary>
    [TestMethod]
    public async Task LoadLastCallTimeAsync_ShouldReturnFalseAndPinWarning_WhenTheDatabaseCallIsCancelled()
    {
        var service = CreateService(new CancellingContextFactory());

        var result = await service.LoadAsync(CallerName, testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Warning));
    }

    /// <summary>
    /// Checks that the times with and without a league instance go into the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task LoadAllAsync_ShouldSetAllTimes_WhenTheCallerNameExists()
    {
        await AddLastApiCallAsync(MondayUtc);
        await AddLastApiCallAsync(MondayUtc, LeagueInstanceExternalId);
        var service = CreateService(_contextFactory);

        var result = await service.LoadAllAsync(testContext.CancellationToken);

        Assert.IsTrue(result);
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            string.Empty,
            MondayUtc,
            Arg.Any<CancellationToken>());
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            MondayUtc,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the time of a caller name that no longer exists isn't loaded.
    /// </summary>
    [TestMethod]
    public async Task LoadAllAsync_ShouldSkipTheTime_WhenTheCallerNameDoesNotExist()
    {
        _ = _apiCallerNames.FindAllCallerNames().Returns(["TestOtherCallerName"]);
        await AddLastApiCallAsync(MondayUtc);
        var service = CreateService(_contextFactory);

        _ = await service.LoadAllAsync(testContext.CancellationToken);

        _ = await _limitedCallRegister.DidNotReceiveWithAnyArgs().SetLastCallTimeAsync(default!, default!, default, default);
    }

    /// <summary>
    /// Checks that an error from the database gives false.
    /// </summary>
    [TestMethod]
    public async Task LoadAllAsync_ShouldReturnFalse_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(new ThrowingContextFactory());

        var result = await service.LoadAllAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that the time goes into the database and the limited-call register, with and without an older time.
    /// </summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task SaveAsync_ShouldSetTheSavedTime_WhenTheTimeIsSaved(bool hasOlderTime)
    {
        if (hasOlderTime)
        {
            await AddLastApiCallAsync(MondayUtc.AddDays(-1));
        }

        var service = CreateService(_contextFactory);

        var result = await service.SaveAsync(CallerName, MondayUtc, testContext.CancellationToken);

        Assert.IsTrue(result);
        Assert.AreEqual(MondayUtc, await GetSavedLastCallTimeAsync());
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            string.Empty,
            MondayUtc,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that the time is saved for the given league, and the time without a league stays the same.
    /// </summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task SaveAsync_ShouldSaveTheTimeOfTheLeague_WhenALeagueIsGiven(bool hasOlderTime)
    {
        var sundayUtc = MondayUtc.AddDays(-1);
        await AddLastApiCallAsync(sundayUtc);

        if (hasOlderTime)
        {
            await AddLastApiCallAsync(sundayUtc, LeagueInstanceExternalId);
        }

        var service = CreateService(_contextFactory);

        var result = await service.SaveAsync(
            CallerName,
            LeagueInstanceExternalId,
            MondayUtc,
            testContext.CancellationToken);

        Assert.IsTrue(result);
        Assert.AreEqual(MondayUtc, await GetSavedLastCallTimeAsync(LeagueInstanceExternalId));
        Assert.AreEqual(sundayUtc, await GetSavedLastCallTimeAsync());
        _ = await _limitedCallRegister.Received(1).SetLastCallTimeAsync(
            CallerName,
            LeagueInstanceExternalId,
            MondayUtc,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that a limited-call register that doesn't take the time gives false.
    /// </summary>
    [TestMethod]
    public async Task SaveAsync_ShouldReturnFalse_WhenTheLastCallTimeIsNotSet()
    {
        _ = _limitedCallRegister.SetLastCallTimeAsync(default!, default!, default, default).ReturnsForAnyArgs(false);
        var service = CreateService(_contextFactory);

        var result = await service.SaveAsync(CallerName, MondayUtc, testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that an error from the database gives false and puts no time into the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task SaveAsync_ShouldReturnFalseAndSetNoTime_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(new ThrowingContextFactory());

        var result = await service.SaveAsync(CallerName, MondayUtc, testContext.CancellationToken);

        Assert.IsFalse(result);
        _ = await _limitedCallRegister.DidNotReceiveWithAnyArgs().SetLastCallTimeAsync(default!, default!, default, default);
    }

    /// <summary>
    /// Saves a last-call time of the test caller name, for a league instance when one is given.
    /// </summary>
    private async Task AddLastApiCallAsync(DateTime calledAtUtc, string leagueInstanceExternalId = "")
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);
        _ = context.LastApiCalls.Add(new LastApiCallDb
        {
            CallerName = CallerName,
            LeagueInstanceExternalId = leagueInstanceExternalId,
            CalledAtUtc = calledAtUtc,
        });
        _ = await context.SaveChangesAsync(testContext.CancellationToken);
    }

    private LastApiCallService CreateService(IDbContextFactory<FantasyInformatorDbContext> contextFactory) =>
        new(contextFactory, _limitedCallRegister, _apiCallerNames, _noticeBoard);

    /// <summary>
    /// Returns the only last-call time saved for a league instance, and throws when there is none or more than one.
    /// </summary>
    private async Task<DateTime> GetSavedLastCallTimeAsync(string leagueInstanceExternalId = "")
    {
        await using var context = await _contextFactory.CreateDbContextAsync(testContext.CancellationToken);

        return await context.LastApiCalls
            .AsNoTracking()
            .Where(lastApiCall => lastApiCall.LeagueInstanceExternalId == leagueInstanceExternalId)
            .Select(lastApiCall => lastApiCall.CalledAtUtc)
            .SingleAsync(testContext.CancellationToken);
    }

    private sealed class ThrowingContextFactory : IDbContextFactory<FantasyInformatorDbContext>
    {
        public FantasyInformatorDbContext CreateDbContext() =>
            throw new NotSupportedException();

        public Task<FantasyInformatorDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new TestDbException();
    }

    private sealed class CancellingContextFactory : IDbContextFactory<FantasyInformatorDbContext>
    {
        public FantasyInformatorDbContext CreateDbContext() =>
            throw new NotSupportedException();

        public Task<FantasyInformatorDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new OperationCanceledException();
    }

    private sealed class TestDbException : DbException
    {
        public TestDbException()
        {
        }

        public TestDbException(string message)
            : base(message)
        {
        }

        public TestDbException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
