using System.Data.Common;
using FantasyInformator.Database.Context;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Settings;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="DatabaseWakeUpService"/> with a database that answers, gives an error or never answers.
/// </summary>
[TestClass]
public sealed class DatabaseWakeUpServiceTests(TestContext testContext)
{
    private static readonly TimeSpan ShortTimeout = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan LongTimeout = TimeSpan.FromMinutes(1);

    private RecordingNoticeBoard _noticeBoard = null!;
    private FantasyInformatorDbContext _contextWithoutDatabase = null!;

    /// <summary>
    /// Makes the notice board that records the pinned notices, and a SQL Server context that skips opening the
    /// connection and running commands, so it answers without a database.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _noticeBoard = new RecordingNoticeBoard();
        var options = new DbContextOptionsBuilder<FantasyInformatorDbContext>()
            .UseSqlServer()
            .AddInterceptors(new SkipConnectionOpenInterceptor(), new SkipCommandInterceptor())
            .Options;
        _contextWithoutDatabase = new FantasyInformatorDbContext(options);
    }

    /// <summary>
    /// Disposes the context without a database.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _contextWithoutDatabase.DisposeAsync();

    /// <summary>
    /// Checks that a database that answers gives true.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldReturnTrue_WhenTheDatabaseAnswers()
    {
        var service = CreateService(_ => Task.FromResult(_contextWithoutDatabase), LongTimeout);

        var result = await service.WakeUpAsync(testContext.CancellationToken);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Checks that a database that answers pins no notice.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldPinNoNotice_WhenTheDatabaseAnswers()
    {
        var service = CreateService(_ => Task.FromResult(_contextWithoutDatabase), LongTimeout);

        _ = await service.WakeUpAsync(testContext.CancellationToken);

        Assert.IsEmpty(_noticeBoard.Notices);
    }

    /// <summary>
    /// Checks that an error from the database pins one error notice for the user.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldPinThatTheDatabaseIsUnavailable_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(_ => throw new TestDbException());

        _ = await service.WakeUpAsync(testContext.CancellationToken);

        AssertPinnedUnavailable();
    }

    /// <summary>
    /// Checks that a database that does not answer within the wake-up timeout pins one error notice for the user.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldPinThatTheDatabaseIsUnavailable_WhenTheDatabaseDoesNotAnswerInTime()
    {
        var service = CreateService(WaitForever);

        _ = await service.WakeUpAsync(testContext.CancellationToken);

        AssertPinnedUnavailable();
    }

    /// <summary>
    /// Checks that an error from the database gives false.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldReturnFalse_WhenTheDatabaseGivesAnError()
    {
        var service = CreateService(_ => throw new TestDbException());

        var result = await service.WakeUpAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a database that does not answer within the wake-up timeout gives false.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldReturnFalse_WhenTheDatabaseDoesNotAnswerInTime()
    {
        var service = CreateService(WaitForever);

        var result = await service.WakeUpAsync(testContext.CancellationToken);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that a cancelled token from the caller throws an <see cref="OperationCanceledException"/>.
    /// </summary>
    [TestMethod]
    public async Task WakeUpAsync_ShouldThrow_WhenTheCallerCancels()
    {
        var service = CreateService(WaitForever);
        using var callerSource = new CancellationTokenSource();
        await callerSource.CancelAsync();

        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => service.WakeUpAsync(callerSource.Token));
    }

    private static async Task<FantasyInformatorDbContext> WaitForever(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        return null!;
    }

    private DatabaseWakeUpService CreateService(Func<CancellationToken, Task<FantasyInformatorDbContext>> create) =>
        CreateService(create, ShortTimeout);

    private DatabaseWakeUpService CreateService(
        Func<CancellationToken, Task<FantasyInformatorDbContext>> create,
        TimeSpan wakeUpTimeout) =>
        new(
            new StubContextFactory(create),
            Options.Create(new DatabaseSettings { WakeUpTimeout = wakeUpTimeout }),
            _noticeBoard);

    private void AssertPinnedUnavailable()
    {
        var notice = Assert.ContainsSingle(_noticeBoard.Notices);
        Assert.AreEqual(NoticeLevel.Error, notice.Severity);
        Assert.IsTrue(notice.ShowToUser);
    }

    private sealed class RecordingNoticeBoard : INoticeBoard
    {
        public List<Notice> Notices { get; } = [];

        public void Pin(Notice notice) =>
            Notices.Add(notice);
    }

    private sealed class StubContextFactory(Func<CancellationToken, Task<FantasyInformatorDbContext>> create)
        : IDbContextFactory<FantasyInformatorDbContext>
    {
        public FantasyInformatorDbContext CreateDbContext() =>
            throw new NotSupportedException();

        public Task<FantasyInformatorDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            create(cancellationToken);
    }

    private sealed class SkipConnectionOpenInterceptor : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class SkipCommandInterceptor : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(0));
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
