using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="EntityService{TModel, TDatabaseModel}"/> through <see cref="PlayerService"/>, with a stand-in for
/// each service it uses.
/// </summary>
[TestClass]
public sealed class EntityServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";

    private IDatabaseReadService _databaseReadService = null!;
    private IDatabaseWriteService _databaseWriteService = null!;
    private IDatabaseModelComparer _databaseModelComparer = null!;
    private ILastApiCallService _lastApiCallService = null!;
    private ILimitedCallRegister _limitedCallRegister = null!;
    private INoticeBoard _noticeBoard = null!;
    private PlayerService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseReadService = Substitute.For<IDatabaseReadService>();
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _databaseModelComparer = Substitute.For<IDatabaseModelComparer>();
        _lastApiCallService = Substitute.For<ILastApiCallService>();
        _limitedCallRegister = Substitute.For<ILimitedCallRegister>();
        _ = _limitedCallRegister.SetLastCallTime(default!, default).ReturnsForAnyArgs(true);
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new PlayerService(
            _databaseReadService,
            _databaseWriteService,
            _databaseModelComparer,
            _lastApiCallService,
            _limitedCallRegister,
            _noticeBoard);
    }

    /// <summary>
    /// Checks that the service returns the database models the read service gives, as models.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTheDatabaseModelsAsModels_WhenCalledAsync()
    {
        var playerDbs = new List<PlayerDb>
        {
            new() { Id = Guid.NewGuid(), ExternalId = "TestExternalId", Name = "TestPlayer" },
        };
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(playerDbs));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(["TestPlayer"], result.Select(player => player.Name).ToList());
    }

    /// <summary>
    /// Checks that the service returns null when the read service gives null.
    /// </summary>
    [TestMethod]
    public async Task GetAllAsync_ShouldReturnNull_WhenTheReadFails()
    {
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>(null));

        var result = await _service.GetAllAsync(testContext.CancellationToken);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that the service gives the write service each model as a database model in the list of its tracking state,
    /// and leaves out the unchanged ones.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldGiveTheWriteServiceTheListOfEachState_WhenModelsHaveDifferentStates()
    {
        List<Player> players =
        [
            CreatePlayer("TestNewPlayer", TrackingState.New),
            CreatePlayer("TestPendingPlayer", TrackingState.Pending),
            CreatePlayer("TestDeletedPlayer", TrackingState.Deleted),
            CreatePlayer("TestUnchangedPlayer", TrackingState.Unchanged),
        ];

        _ = await _service.SaveAllAsync(players, testContext.CancellationToken);

        _ = await _databaseWriteService.Received(1).SaveAllAsync(
            Arg.Is<IReadOnlyList<PlayerDb>>(toAdd => toAdd.Count == 1 && toAdd[0].Name == "TestNewPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toUpdate => toUpdate.Count == 1 && toUpdate[0].Name == "TestPendingPlayer"),
            Arg.Is<IReadOnlyList<PlayerDb>>(toDelete => toDelete.Count == 1 && toDelete[0].Name == "TestDeletedPlayer"),
            testContext.CancellationToken);
    }

    /// <summary>
    /// Checks that a successful save puts the timestamp of the imported data in the limited-call register.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldSetTheLastCallTime_WhenEverythingIsSaved()
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        SetSaveResults(areModelsSaved: true, isLastCallTimeSaved: true);

        var result = await _service.SaveAllAsync(
            new ImportedData<Player>([], timestamp, CallerName),
            testContext.CancellationToken);

        Assert.IsTrue(result);
        _ = _limitedCallRegister.Received(1).SetLastCallTime(CallerName, timestamp);
    }

    /// <summary>
    /// Checks that a failed save leaves the limited-call register unchanged and pins one Error notice.
    /// </summary>
    [TestMethod]
    [DataRow(false, true)]
    [DataRow(true, false)]
    public async Task SaveAllAsync_ShouldNotSetTheLastCallTime_WhenASaveFails(
        bool areModelsSaved,
        bool isLastCallTimeSaved)
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        SetSaveResults(areModelsSaved, isLastCallTimeSaved);

        var result = await _service.SaveAllAsync(
            new ImportedData<Player>([], timestamp, CallerName),
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _ = _limitedCallRegister.DidNotReceiveWithAnyArgs().SetLastCallTime(default!, default);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Checks that a limited-call register that doesn't take the time gives false and pins one Error notice.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldReturnFalseAndPinError_WhenTheLastCallTimeIsNotSet()
    {
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        SetSaveResults(areModelsSaved: true, isLastCallTimeSaved: true);
        _ = _limitedCallRegister.SetLastCallTime(default!, default).ReturnsForAnyArgs(false);

        var result = await _service.SaveAllAsync(
            new ImportedData<Player>([], timestamp, CallerName),
            testContext.CancellationToken);

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    private static Player CreatePlayer(string name, TrackingState state) =>
        new() { Id = Guid.NewGuid(), ExternalId = $"{name}ExternalId", Name = name, State = state };

    /// <summary>
    /// Sets what the stand-ins return for an empty database and for both saves.
    /// </summary>
    private void SetSaveResults(bool areModelsSaved, bool isLastCallTimeSaved)
    {
        _ = _databaseReadService.GetAllAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IEnumerable<PlayerDb>?>([]));
        _ = _databaseReadService.GetKeyMappingsAsync<PlayerDb>(testContext.CancellationToken)
            .Returns(Task.FromResult<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>?>(
                new Dictionary<Type, IReadOnlyDictionary<string, Guid>>()));
        _ = _databaseModelComparer.GetMissingUniqueKeysByReferencedTable(
                Arg.Any<IEnumerable<PlayerDb>>(),
                Arg.Any<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>>())
            .Returns([]);
        _ = _databaseWriteService.SaveAllAsync(
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                testContext.CancellationToken)
            .Returns(areModelsSaved);
        _ = _lastApiCallService.SaveAsync(CallerName, Arg.Any<DateTime>(), testContext.CancellationToken)
            .Returns(isLastCallTimeSaved);
    }
}
