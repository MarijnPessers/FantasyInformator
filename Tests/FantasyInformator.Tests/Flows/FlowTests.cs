using System.Collections.Immutable;
using System.Text.Json;
using AutoFixture;
using FantasyInformator.Database.Context;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Domain.Administration;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Service.Sleeper.Settings;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using FantasyInformator.State.Extensions;
using FantasyInformator.State.Store;
using FantasyInformator.Tests.StandIns;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using DatabaseTexts = FantasyInformator.Database.Resources.Texts;
using IDatabasePlayerService = FantasyInformator.Database.Services.Players.IPlayerService;
using ISleeperPlayerService = FantasyInformator.Service.Sleeper.Services.IPlayerService;

namespace FantasyInformator.Tests.Flows;

/// <summary>
/// The base of the flow tests: runs the real code with stand-ins, such as those for the web calls and the disk.
/// </summary>
public abstract class FlowTests
{
    protected const int StoredSeasonYear = 2001;

    protected const string BrokenDataFileText = "TestBrokenDataFile";

    // An NFL team that a seed puts in the database.
    private const string StoredNflTeam = "KC";

    private Fixture _fixture = null!;
    private ServiceProvider _serviceProvider = null!;
    private List<AsyncServiceScope> _sessions = null!;
    private IReadOnlyList<Player> _players = [];

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// The caller name of the players call.
    /// </summary>
    protected static string PlayersCallerName { get; } =
        $"{typeof(ISleeperPlayerService).Namespace}.PlayerService.{nameof(ISleeperPlayerService.GetPlayersAsync)}";

    /// <summary>
    /// The time in a data file that a test adds.
    /// </summary>
    protected static DateTime DataFileTimeUtc { get; } = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    protected SleeperStandIn Sleeper { get; private set; } = null!;

    protected DatabaseStandIn Database { get; private set; } = null!;

    protected TextFileStandIn Files { get; private set; } = null!;

    protected TransactionListener TransactionListener { get; private set; } = null!;

    protected IDatabaseWakeUpService DatabaseWakeUpService { get; private set; } = null!;

    protected StateStandIns StateStandIns { get; private set; } = null!;

    /// <summary>
    /// Replaces the player service by one without the attribute of a limited call when true.
    /// </summary>
    protected bool UsesPlayerServiceWithoutLimitedCall { get; set; }

    /// <summary>
    /// The user session that the test runs in.
    /// </summary>
    protected AsyncServiceScope Session { get; private set; }

    /// <summary>
    /// The last answer text or raw data that the test set.
    /// </summary>
    protected string RawData { get; private set; } = string.Empty;

    protected ApplicationState ApplicationState => GetApplicationState(Session);

    protected ImmutableList<Notice> Notices =>
        Session.ServiceProvider.GetRequiredService<IStore>().GetState<NoticeState>().Notices;

    /// <summary>
    /// Makes the stand-ins and the services.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        CreateSleeperStandIn();
        CreateInMemoryDatabase();
        CreateInMemoryFiles();
        CreateTransactionListener();
        CreateDatabaseWakeUpStandIn();
        CreateStateStandIns();
        CreateServiceProvider();
    }

    /// <summary>
    /// Disposes the services and the stand-ins.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup()
    {
        await DisposeServiceProviderAsync();
        DisposeSleeperStandIn();
    }

    /// <summary>
    /// Adds a data file with players that aren't saved yet.
    /// </summary>
    protected void AddDataFile() => AddDataFile(CreatePlayersText());

    /// <summary>
    /// Adds a data file with this raw data.
    /// </summary>
    protected void AddDataFile(string rawData)
    {
        RawData = rawData;
        Files.Add(
            GetDataFilePath(),
            JsonSerializer.Serialize(new ImportedData<string>([rawData], DataFileTimeUtc, CallerName: null)));
    }

    /// <summary>
    /// Adds a data file whose text can't be read as JSON.
    /// </summary>
    protected void AddBrokenDataFile() => Files.Add(GetDataFilePath(), BrokenDataFileText);

    /// <summary>
    /// Makes the database give an error when the last-call time is read.
    /// </summary>
    protected void MakeLastCallTimeLoadFail() => Database.MakeReadFail<LastApiCall>();

    /// <summary>
    /// Sets an answer with this text.
    /// </summary>
    protected void SetAnswer(string answerText)
    {
        RawData = answerText;
        Sleeper.SetAnswer(answerText);
    }

    /// <summary>
    /// Sets an answer with a text that arrives only when the test lets it.
    /// </summary>
    protected void SetAnswerThatWaits(string answerText)
    {
        RawData = answerText;
        Sleeper.SetAnswerThatWaits(answerText);
    }

    /// <summary>
    /// Sets an answer with a status outside the 200 range.
    /// </summary>
    protected void SetFailedStatusAnswer() => Sleeper.SetFailedStatus();

    /// <summary>
    /// Makes the web call time out.
    /// </summary>
    protected void SetTimeoutAnswer() => Sleeper.SetTimeout();

    /// <summary>
    /// Sets an answer that can't be read as JSON.
    /// </summary>
    protected void SetBrokenAnswer() => SetAnswer("TestBrokenAnswer");

    /// <summary>
    /// Makes a player with a made-up name.
    /// </summary>
    protected Player CreatePlayer(string externalId, string? nflTeamExternalId) =>
        new()
        {
            ExternalId = externalId,
            Name = _fixture.Create<string>(),
            CurrentNflTeam = nflTeamExternalId is null ? null : new NflTeam { ExternalId = nflTeamExternalId },
        };

    /// <summary>
    /// Makes three players, one of them without an NFL team, and returns the answer text with them.
    /// </summary>
    protected string CreatePlayersText()
    {
        _players =
        [
            CreatePlayer("TestPlayer1", StoredNflTeam),
            CreatePlayer("TestPlayer2", StoredNflTeam),
            CreatePlayer("TestPlayer3", nflTeamExternalId: null),
        ];

        return SleeperAnswers.CreatePlayersText(_players);
    }

    /// <summary>
    /// Makes a user session with its own state.
    /// </summary>
    protected AsyncServiceScope CreateSession()
    {
        var session = _serviceProvider.CreateAsyncScope();
        _sessions.Add(session);

        return session;
    }

    /// <summary>
    /// Sends the action that imports all players.
    /// </summary>
    protected Task ImportAllPlayersAsync() => ImportAllPlayersAsync(Session);

    /// <summary>
    /// Sends the action that imports all players in this user session.
    /// </summary>
    protected Task ImportAllPlayersAsync(AsyncServiceScope session) =>
        session.ServiceProvider.GetRequiredService<ISender<ClientPipeline>>()
            .Send(new PlayerState.ImportAllPlayersAction(), Sleeper.CallerToken)
            .AsTask();

    /// <summary>
    /// Puts a last-call time in the database, and not in the state of the test.
    /// </summary>
    protected async Task StoreLastCallTimeAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc)
    {
        var lastApiCallService = CreateSession().ServiceProvider.GetRequiredService<ILastApiCallService>();

        var isSaved = await lastApiCallService.SaveAsync(
            callerName,
            leagueInstanceExternalId,
            calledAtUtc,
            TestContext.CancellationToken);

        Assert.IsTrue(isSaved);
    }

    /// <summary>
    /// Returns the timeout of the players call.
    /// </summary>
    protected TimeSpan GetPlayersTimeout() =>
        _serviceProvider.GetRequiredService<LimitedCallerNames>().FindLimitedCall(PlayersCallerName)!.Timeout;

    /// <summary>
    /// Returns the application state of a user session.
    /// </summary>
    protected static ApplicationState GetApplicationState(AsyncServiceScope session) =>
        session.ServiceProvider.GetRequiredService<IStore>().GetState<ApplicationState>();

    /// <summary>
    /// Returns the players in the database.
    /// </summary>
    protected async Task<IReadOnlyList<Player>> GetSavedPlayersAsync()
    {
        var players = await CreateSession().ServiceProvider.GetRequiredService<IDatabasePlayerService>()
            .GetAllAsync(TestContext.CancellationToken);

        return [.. players!];
    }

    /// <summary>
    /// Returns the last-call times in the database.
    /// </summary>
    protected async Task<IReadOnlyList<LastApiCall>> GetSavedLastApiCallsAsync()
    {
        // A new session starts without last-call times, so its state holds only those of the database.
        var session = CreateSession();
        var isLoaded = await session.ServiceProvider.GetRequiredService<ILastApiCallService>()
            .LoadAllAsync(TestContext.CancellationToken);

        Assert.IsTrue(isLoaded);

        return GetApplicationState(session).LastApiCalls;
    }

    /// <summary>
    /// Returns what the only data file holds.
    /// </summary>
    protected ImportedData<string> ReadDataFile() =>
        JsonSerializer.Deserialize<ImportedData<string>>(Files.OnlyText)!;

    /// <summary>
    /// Checks that the players are in the database.
    /// </summary>
    protected async Task AssertPlayersSavedAsync()
    {
        var savedPlayers = await GetSavedPlayersAsync();

        Assert.HasCount(_players.Count, savedPlayers);

        foreach (var player in _players)
        {
            var savedPlayer = savedPlayers.Single(savedPlayer => savedPlayer.ExternalId == player.ExternalId);

            Assert.AreEqual(player.Name, savedPlayer.Name);
            Assert.AreEqual(player.CurrentNflTeam is not null, savedPlayer.CurrentNflTeamId is not null);
        }
    }

    /// <summary>
    /// Checks that the database and the state hold the same last-call time.
    /// </summary>
    protected async Task AssertLastCallTimeSavedAsync()
    {
        var savedLastApiCall = Assert.ContainsSingle(await GetSavedLastApiCallsAsync());
        var lastApiCall = Assert.ContainsSingle(ApplicationState.LastApiCalls);

        Assert.AreEqual(savedLastApiCall.CallerName, lastApiCall.CallerName);
        Assert.AreEqual(savedLastApiCall.CalledAtUtc, lastApiCall.CalledAtUtc);
    }

    /// <summary>
    /// Checks that the database holds no last-call time.
    /// </summary>
    protected async Task AssertLastCallTimeNotSavedAsync() => Assert.IsEmpty(await GetSavedLastApiCallsAsync());

    /// <summary>
    /// Checks that the transaction around the save is undone.
    /// </summary>
    protected void AssertTransactionUndone()
    {
        Assert.IsTrue(TransactionListener.IsUndone);
        Assert.IsFalse(TransactionListener.IsCompleted);
    }

    /// <summary>
    /// Checks that there is no data file.
    /// </summary>
    protected void AssertNoDataFile() => Assert.IsFalse(Files.HasFile);

    /// <summary>
    /// Checks that the state holds no limited call with unsaved data.
    /// </summary>
    protected void AssertNoUnsavedData() => Assert.IsEmpty(ApplicationState.LimitedCallsWithUnsavedData);

    /// <summary>
    /// Checks that one notice with this severity is pinned, and returns it.
    /// </summary>
    protected Notice AssertOneNoticePinned(NoticeLevel severity) =>
        Assert.ContainsSingle(Notices.Where(notice => notice.Severity == severity));

    /// <summary>
    /// Checks that one Warning notice is pinned.
    /// </summary>
    protected void AssertWarningPinned() => _ = AssertOneNoticePinned(NoticeLevel.Warning);

    /// <summary>
    /// Checks that one Error notice is pinned.
    /// </summary>
    protected void AssertErrorPinned() => _ = AssertOneNoticePinned(NoticeLevel.Error);

    /// <summary>
    /// Checks that a Critical notice is pinned and that it broke the application.
    /// </summary>
    protected void AssertCriticalPinnedAndApplicationBroken()
    {
        var notice = AssertOneNoticePinned(NoticeLevel.Critical);

        Assert.IsTrue(ApplicationState.IsBroken);
        Assert.AreSame(notice, ApplicationState.BreakingNotice);
    }

    /// <summary>
    /// Checks that a notice about what failed is pinned, and then the one that the import isn't saved.
    /// </summary>
    protected void AssertFailureAndImportNotSavedPinned()
    {
        Assert.HasCount(2, Notices);
        Assert.AreNotEqual(DatabaseTexts.ImportNotSavedHeader, Notices[0].Header);
        Assert.AreEqual(DatabaseTexts.ImportNotSavedHeader, Notices[1].Header);
    }

    /// <summary>
    /// Checks that no notice is pinned.
    /// </summary>
    protected void AssertNoNoticePinned() => Assert.IsEmpty(Notices);

    /// <summary>
    /// Makes the stand-in that answers the web calls.
    /// </summary>
    private void CreateSleeperStandIn() => Sleeper = new SleeperStandIn();

    /// <summary>
    /// Makes an in-memory database that holds the NFL teams and one season.
    /// </summary>
    private void CreateInMemoryDatabase()
    {
        Database = new DatabaseStandIn();
        Database.AddSeason(StoredSeasonYear);
    }

    /// <summary>
    /// Makes the stand-in that keeps files in memory.
    /// </summary>
    private void CreateInMemoryFiles() => Files = new TextFileStandIn();

    /// <summary>
    /// Makes the listener that remembers whether the transaction is completed or undone.
    /// </summary>
    private void CreateTransactionListener()
    {
        TransactionListener = new TransactionListener();
        Database.TransactionListener = TransactionListener;
    }

    /// <summary>
    /// Makes the stand-in that answers the wake-up of the database.
    /// </summary>
    private void CreateDatabaseWakeUpStandIn()
    {
        DatabaseWakeUpService = Substitute.For<IDatabaseWakeUpService>();
        _ = DatabaseWakeUpService.WakeUpAsync(Arg.Any<CancellationToken>()).Returns(true);
    }

    /// <summary>
    /// Makes the wrappers around the real limited-call register and the store.
    /// </summary>
    private void CreateStateStandIns() => StateStandIns = new StateStandIns();

    /// <summary>
    /// Registers the services as the application does, with the stand-ins in place.
    /// </summary>
    private void CreateServiceProvider()
    {
        var services = new ServiceCollection();
        _ = services.AddLogging();
        _ = services.AddStateServices(CreateConfiguration());
        AddStandIns(services);
        AddWrappers(services);

        _serviceProvider = services.BuildServiceProvider();
        _sessions = [];
        Session = CreateSession();
    }

    /// <summary>
    /// Makes the settings that the services need.
    /// </summary>
    private static IConfiguration CreateConfiguration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{SleeperSettings.SectionName}:{nameof(SleeperSettings.BaseUrl)}"] = SleeperStandIn.BaseUrl,
                [$"{SharedSettings.SectionName}:{nameof(SharedSettings.SleeperUsername)}"] = "TestUsername",
                [$"{SharedSettings.SectionName}:{nameof(SharedSettings.LimitedCallDataFolder)}"] = "TestFolder",
            })
            .Build();

    /// <summary>
    /// Registers the stand-ins over the real services.
    /// </summary>
    private void AddStandIns(IServiceCollection services)
    {
        _ = services.AddHttpClient(SleeperHttpClient.Name)
            .ConfigurePrimaryHttpMessageHandler(() => Sleeper.MessageHandler);
        _ = services.AddSingleton<IDbContextFactory<FantasyInformatorDbContext>>(Database);
        _ = services.AddSingleton<ITextFileReader>(Files);
        _ = services.AddSingleton<ITextFileWriter>(Files);
        _ = services.AddSingleton(DatabaseWakeUpService);
    }

    /// <summary>
    /// Registers the wrappers around the real limited-call register, the store and the player service.
    /// </summary>
    private void AddWrappers(IServiceCollection services)
    {
        WrapService<ILimitedCallRegister>(
            services,
            (_, limitedCallRegister) => StateStandIns.WrapLimitedCallRegister(limitedCallRegister));
        WrapService<IStore>(services, (_, store) => StateStandIns.WrapStore(store));
        WrapService<ISleeperPlayerService>(
            services,
            (serviceProvider, playerService) => UsesPlayerServiceWithoutLimitedCall
                ? ActivatorUtilities.CreateInstance<PlayerServiceWithoutLimitedCall>(serviceProvider)
                : playerService);
    }

    /// <summary>
    /// Registers a service again, now as what the method wrap makes of the real one.
    /// </summary>
    private static void WrapService<TService>(
        IServiceCollection services,
        Func<IServiceProvider, TService, TService> wrap)
        where TService : class
    {
        var descriptor = services.Last(service => service.ServiceType == typeof(TService));

        services.Add(ServiceDescriptor.Describe(
            typeof(TService),
            serviceProvider => wrap(serviceProvider, (TService)CreateService(serviceProvider, descriptor)),
            descriptor.Lifetime));
    }

    /// <summary>
    /// Makes the real service of a registration.
    /// </summary>
    private static object CreateService(IServiceProvider serviceProvider, ServiceDescriptor descriptor) =>
        descriptor.ImplementationInstance
        ?? descriptor.ImplementationFactory?.Invoke(serviceProvider)
        ?? ActivatorUtilities.CreateInstance(serviceProvider, descriptor.ImplementationType!);

    /// <summary>
    /// Disposes the services.
    /// </summary>
    private async Task DisposeServiceProviderAsync()
    {
        foreach (var session in _sessions)
        {
            await session.DisposeAsync();
        }

        await _serviceProvider.DisposeAsync();
    }

    /// <summary>
    /// Disposes the stand-in that answers the web calls.
    /// </summary>
    private void DisposeSleeperStandIn() => Sleeper.Dispose();

    /// <summary>
    /// Returns the path of the data file of the players call.
    /// </summary>
    private string GetDataFilePath() =>
        _serviceProvider.GetRequiredService<ILimitedCallDataFile>().GetPath(PlayersCallerName);
}
