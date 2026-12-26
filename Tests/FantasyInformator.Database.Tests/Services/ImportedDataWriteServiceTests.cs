using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests <see cref="ImportedDataWriteService"/> with a stand-in for each service it uses.
/// </summary>
[TestClass]
public sealed class ImportedDataWriteServiceTests(TestContext testContext)
{
    private const string CallerName = "TestCallerName";
    private const string LeagueInstanceExternalId = "TestLeagueInstanceExternalId";

    private static readonly DateTime CalledAtUtc = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    private IDatabaseWriteService _databaseWriteService = null!;
    private ILastApiCallService _lastApiCallService = null!;
    private INoticeBoard _noticeBoard = null!;
    private ImportedDataWriteService _service = null!;

    /// <summary>
    /// Makes the service with a stand-in for each service it uses.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseWriteService = Substitute.For<IDatabaseWriteService>();
        _lastApiCallService = Substitute.For<ILastApiCallService>();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _service = new ImportedDataWriteService(_databaseWriteService, _lastApiCallService, _noticeBoard);
    }

    /// <summary>
    /// Checks that a successful save also saves the last-call time and pins no notice.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldSaveTheLastCallTime_WhenTheModelsAreSaved()
    {
        SetSaveResults(areModelsSaved: true, isLastCallTimeSaved: true);

        var result = await SaveAllAsync();

        Assert.IsTrue(result);
        _ = await _lastApiCallService.Received(1).SaveAsync(
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);
        _noticeBoard.DidNotReceiveWithAnyArgs().Pin(default!);
    }

    /// <summary>
    /// Checks that the last-call time isn't saved when the models aren't.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldNotSaveTheLastCallTime_WhenTheModelsAreNotSaved()
    {
        SetSaveResults(areModelsSaved: false, isLastCallTimeSaved: true);

        _ = await SaveAllAsync();

        _ = await _lastApiCallService.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default, default);
    }

    /// <summary>
    /// Checks that a failed save gives false and pins one Error notice.
    /// </summary>
    [TestMethod]
    [DataRow(false, true)]
    [DataRow(true, false)]
    public async Task SaveAllAsync_ShouldReturnFalseAndPinError_WhenASaveFails(
        bool areModelsSaved,
        bool isLastCallTimeSaved)
    {
        SetSaveResults(areModelsSaved, isLastCallTimeSaved);

        var result = await SaveAllAsync();

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => notice.Severity == NoticeLevel.Error));
    }

    /// <summary>
    /// Sets what the stand-ins return for both saves.
    /// </summary>
    private void SetSaveResults(bool areModelsSaved, bool isLastCallTimeSaved)
    {
        _ = _databaseWriteService.SaveAllAsync(
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                Arg.Any<IReadOnlyList<PlayerDb>>(),
                testContext.CancellationToken)
            .Returns(areModelsSaved);
        _ = _lastApiCallService.SaveAsync(
                CallerName,
                LeagueInstanceExternalId,
                CalledAtUtc,
                testContext.CancellationToken)
            .Returns(isLastCallTimeSaved);
    }

    /// <summary>
    /// Saves two empty lists of database models with the caller name, league instance and last-call time.
    /// </summary>
    private Task<bool> SaveAllAsync() =>
        _service.SaveAllAsync<PlayerDb>(
            [],
            [],
            CallerName,
            LeagueInstanceExternalId,
            CalledAtUtc,
            testContext.CancellationToken);
}
