using System.Text.Json;
using FantasyInformator.Domain.Administration;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Tests.StandIns;
using Microsoft.Extensions.DependencyInjection;
using IDatabasePlayerService = FantasyInformator.Database.Services.Players.IPlayerService;

namespace FantasyInformator.Tests.Flows;

/// <summary>
/// Tests the import of all players, a limited call, from the action to the database.
/// </summary>
[TestClass]
public sealed class ImportAllPlayersActionTests : FlowTests
{
    private const string UnknownNflTeam = "TestUnknownNflTeam";

    private const string ChangedPlayerExternalId = "TestChangedPlayer";

    private const string UnchangedPlayerExternalId = "TestUnchangedPlayer";

    private const string MissingPlayerExternalId = "TestMissingPlayer";

    private const string NewPlayerExternalId = "TestNewPlayer";

    private static readonly TimeSpan MaximumWait = TimeSpan.FromSeconds(30);

    private IReadOnlyList<Player> _storedPlayers = [];
    private IReadOnlyList<Player> _answerPlayers = [];
    private Task _firstImport = Task.CompletedTask;
    private Task _secondImport = Task.CompletedTask;
    private AsyncServiceScope _secondSession;

    /// <summary>
    /// Checks that the first import ever saves the players and their time, and leaves no data file.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldSaveThePlayersAndTheLastCallTime_WhenTheCallWasNeverMade()
    {
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        await AssertPlayersSavedAsync();
        await AssertLastCallTimeSavedAsync();
        AssertTransactionCompleted();
        AssertNoDataFile();
        AssertNoUnsavedData();
        AssertNoNoticePinned();
    }

    /// <summary>
    /// Checks that the players are imported when the last-call time in the database is long enough ago.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldCallSleeper_WhenTheTimeoutHasPassed()
    {
        await StoreOldLastCallTimeAsync();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertSleeperCalledOnce();
        await AssertPlayersSavedAsync();
    }

    /// <summary>
    /// Checks that no call is made when the last one was too short ago.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinWarningAndNotCallSleeper_WhenTheTimeoutHasNotPassed()
    {
        await StoreRecentLastCallTimeAsync();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        AssertSleeperNotCalled();
    }

    /// <summary>
    /// Checks that no call is made when the database can't give the last-call time.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinCriticalAndNotCallSleeper_WhenTheLastCallTimeCannotBeLoaded()
    {
        MakeLastCallTimeLoadFail();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        AssertSleeperNotCalled();
    }

    /// <summary>
    /// Checks that the second exception about an unknown last-call time isn't caught.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinCriticalAndNotCallSleeper_WhenTheLastCallTimeStaysUnknown()
    {
        KeepLastCallTimeOutOfTheState();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        AssertSleeperNotCalled();
    }

    /// <summary>
    /// Checks that no call is made when the service method isn't marked as a limited call.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinCriticalAndNotCallSleeper_WhenTheLimitedCallAttributeIsMissing()
    {
        UsePlayerServiceWithoutLimitedCallAttribute();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        AssertSleeperNotCalled();
    }

    /// <summary>
    /// Checks that an answer outside the 200 range counts as an empty list, and the last-call time is still saved.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorAndSaveTheLastCallTime_WhenSleeperAnswersOutsideThe200Range()
    {
        SetFailedStatusAnswer();

        await ImportAllPlayersAsync();

        AssertErrorPinned();
        await AssertNoPlayersSavedAsync();
        await AssertLastCallTimeSavedAsync();
        AssertNoDataFile();
    }

    /// <summary>
    /// Checks that nothing is written or saved when the call times out.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinWarningAndSaveNothing_WhenSleeperDoesNotAnswerInTime()
    {
        SetTimeoutAnswer();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        AssertNoDataFile();
        await AssertNoPlayersSavedAsync();
        await AssertLastCallTimeNotSavedAsync();
    }

    /// <summary>
    /// Checks that nothing is written or saved when the import is cancelled during the web call.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinWarningAndSaveNothing_WhenTheImportIsCancelled()
    {
        CancelTheImportDuringTheWebCall();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        AssertNoDataFile();
        await AssertNoPlayersSavedAsync();
        await AssertLastCallTimeNotSavedAsync();
    }

    /// <summary>
    /// Checks that the notice holds the full text meant for the data file when that file can't be written.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinCriticalWithTheTextForTheDataFile_WhenTheDataFileCannotBeWritten()
    {
        SetPlayersAnswer();
        MakeDataFileWriteFail();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        AssertNoticeHoldsTheTextForTheDataFile();
        await AssertNoPlayersSavedAsync();
    }

    /// <summary>
    /// Checks that the data file keeps the exact answer text when that text can't be read as JSON.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorAndKeepTheRawData_WhenTheAnswerCannotBeRead()
    {
        SetBrokenAnswer();

        await ImportAllPlayersAsync();

        AssertErrorPinned();
        AssertDataFileHoldsTheRawData();
        AssertLimitedCallHasUnsavedData();
        await AssertNoPlayersSavedAsync();
    }

    /// <summary>
    /// Checks that the data file keeps the exact answer text when a player in it can't be mapped.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorAndKeepTheRawData_WhenAPlayerCannotBeMapped()
    {
        SetAnswerWithUnmappablePlayer();

        await ImportAllPlayersAsync();

        AssertErrorPinned();
        AssertDataFileHoldsTheRawData();
        AssertLimitedCallHasUnsavedData();
        await AssertNoPlayersSavedAsync();
    }

    /// <summary>
    /// Checks that new players are added, changed ones updated and all others left as they are.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldSaveOnlyNewAndChangedPlayers_WhenPlayersAreAlreadyStored()
    {
        await StorePlayersAsync();
        SetAnswerWithNewChangedAndUnchangedPlayers();

        await ImportAllPlayersAsync();

        await AssertNewPlayerAddedAsync();
        await AssertChangedPlayerKeptItsIdAsync();
        await AssertUnchangedPlayerNotSavedAsync();
        await AssertPlayerMissingFromTheAnswerNotDeletedAsync();
    }

    /// <summary>
    /// Checks that the data file stays when the stored players can't be read.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinCriticalAndKeepTheRawData_WhenTheStoredPlayersCannotBeRead()
    {
        SetPlayersAnswer();
        MakeStoredPlayersReadFail();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        await AssertLastCallTimeNotSavedAsync();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that nothing is saved when a player has an NFL team that isn't in the database.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorWithTheNflTeamAndSaveNothing_WhenAnNflTeamIsNotStored()
    {
        SetAnswerWithUnknownNflTeam();

        await ImportAllPlayersAsync();

        AssertErrorNamesTheNflTeam();
        await AssertNoPlayersSavedAsync();
        await AssertLastCallTimeNotSavedAsync();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the data file stays when the players can't be saved.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorsAndKeepTheRawData_WhenThePlayersCannotBeSaved()
    {
        SetPlayersAnswer();
        MakePlayersSaveFail();

        await ImportAllPlayersAsync();

        AssertFailureAndImportNotSavedPinned();
        AssertTransactionUndone();
        await AssertLastCallTimeNotSavedAsync();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the save of the players is undone when their last-call time can't be saved.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorsAndUndoTheSave_WhenTheLastCallTimeCannotBeSaved()
    {
        SetPlayersAnswer();
        MakeLastCallTimeSaveFail();

        await ImportAllPlayersAsync();

        AssertFailureAndImportNotSavedPinned();
        AssertTransactionUndone();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the whole save is undone when the state can't take the last-call time.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorsAndUndoTheSave_WhenTheStateCannotBeUpdated()
    {
        SetPlayersAnswer();
        MakeStateUpdateFail();

        await ImportAllPlayersAsync();

        AssertFailureAndImportNotSavedPinned();
        AssertTransactionUndone();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the state keeps the new last-call time when the transaction can't be completed.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldKeepTheLastCallTimeInTheState_WhenTheTransactionCannotBeCompleted()
    {
        SetPlayersAnswer();
        MakeTransactionFail();

        await ImportAllPlayersAsync();

        AssertStateHoldsTheLastCallTime();
        AssertCriticalPinnedAndApplicationBroken();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the players stay saved when the data file can't be deleted.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinWarningAndKeepThePlayers_WhenTheDataFileCannotBeDeleted()
    {
        SetPlayersAnswer();
        MakeDataFileDeleteFail();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        await AssertPlayersSavedAsync();
        AssertLimitedCallHasUnsavedData();
    }

    /// <summary>
    /// Checks that a data file is saved with its own time, even when the last call was too short ago.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldSaveTheDataFileAndNotCallSleeper_WhenThereIsADataFile()
    {
        await StoreRecentLastCallTimeAsync();
        AddDataFile();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        AssertSleeperNotCalled();
        await AssertPlayersSavedAsync();
        await AssertLastCallTimeIsTheTimeInTheDataFileAsync();
        AssertNoDataFile();
        AssertNoUnsavedData();
    }

    /// <summary>
    /// Checks that every import fails the same way while the data file can't be read.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorWithTheTextOfTheDataFileEachTime_WhenTheDataFileIsBroken()
    {
        AddBrokenDataFile();

        await ImportAllPlayersAsync();
        await ImportAllPlayersAsync();

        AssertErrorWithTheTextOfTheDataFilePinnedTwice();
        AssertBrokenDataFileKept();
        AssertSleeperNotCalled();
    }

    /// <summary>
    /// Checks that the data file stays when a player in it can't be mapped.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldPinErrorAndKeepTheDataFile_WhenAPlayerInTheDataFileCannotBeMapped()
    {
        AddDataFileWithUnmappablePlayer();

        await ImportAllPlayersAsync();

        AssertWarningPinned();
        AssertErrorPinned();
        AssertSleeperNotCalled();
        await AssertNoPlayersSavedAsync();
        AssertDataFileHoldsTheRawData();
    }

    /// <summary>
    /// Checks that the next import saves the data that an earlier import couldn't save.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldSaveThePlayersWithOneCall_WhenTheEarlierSaveFailed()
    {
        SetPlayersAnswer();
        MakePlayersSaveFail();
        await ImportAllPlayersAsync();
        MakePlayersSaveWork();

        await ImportAllPlayersAsync();

        AssertSleeperCalledOnce();
        await AssertPlayersSavedAsync();
        AssertNoDataFile();
        AssertNoUnsavedData();
    }

    /// <summary>
    /// Checks that a second import, in another user session, waits until the first one ends.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldWaitForTheFirstImport_WhenTwoSessionsImportAtTheSameTime()
    {
        SetPlayersAnswerThatWaits();

        StartImportInTwoSessions();
        AssertSecondImportWaits();
        await FinishBothImportsAsync();

        AssertSleeperCalledOnce();
        await AssertPlayersSavedAsync();
    }

    /// <summary>
    /// Checks that an import that throws doesn't block the next one.
    /// </summary>
    [TestMethod]
    public async Task ImportAllPlayersAction_ShouldImportThePlayers_WhenTheEarlierImportThrew()
    {
        SetNoConnectionAnswer();
        await ImportAllPlayersAsync();
        SetPlayersAnswer();

        await ImportAllPlayersAsync();

        AssertCriticalPinnedAndApplicationBroken();
        await AssertPlayersSavedAsync();
    }

    /// <summary>
    /// Sets an answer with three players.
    /// </summary>
    private void SetPlayersAnswer() => SetAnswer(CreatePlayersText());

    /// <summary>
    /// Checks that the transaction around the save is completed.
    /// </summary>
    private void AssertTransactionCompleted()
    {
        Assert.IsTrue(TransactionListener.IsCompleted);
        Assert.IsFalse(TransactionListener.IsUndone);
    }

    /// <summary>
    /// Puts a last-call time in the database that is longer ago than the timeout.
    /// </summary>
    private Task StoreOldLastCallTimeAsync() =>
        StoreLastCallTimeAsync(PlayersCallerName, string.Empty, DateTime.UtcNow - (GetPlayersTimeout() * 2));

    /// <summary>
    /// Checks that one web call is made.
    /// </summary>
    private void AssertSleeperCalledOnce() => Assert.AreEqual(1, Sleeper.CallCount);

    /// <summary>
    /// Puts a last-call time in the database that is shorter ago than the timeout.
    /// </summary>
    private Task StoreRecentLastCallTimeAsync() =>
        StoreLastCallTimeAsync(PlayersCallerName, string.Empty, DateTime.UtcNow - (GetPlayersTimeout() / 2));

    /// <summary>
    /// Checks that no web call is made.
    /// </summary>
    private void AssertSleeperNotCalled() => Assert.AreEqual(0, Sleeper.CallCount);

    /// <summary>
    /// Makes the load of the last-call time return true without putting it in the state.
    /// </summary>
    private void KeepLastCallTimeOutOfTheState() => StateStandIns.KeepsLastCallTimeOut = true;

    /// <summary>
    /// Replaces the player service with one whose method has no limited call attribute.
    /// </summary>
    private void UsePlayerServiceWithoutLimitedCallAttribute() => UsesPlayerServiceWithoutLimitedCall = true;

    /// <summary>
    /// Checks that the database holds no players.
    /// </summary>
    private async Task AssertNoPlayersSavedAsync() => Assert.IsEmpty(await GetSavedPlayersAsync());

    /// <summary>
    /// Makes the import be cancelled while the web call runs.
    /// </summary>
    private void CancelTheImportDuringTheWebCall() => Sleeper.SetCancelledCall();

    /// <summary>
    /// Makes the disk refuse to write the data file.
    /// </summary>
    private void MakeDataFileWriteFail() => Files.RefusesWrite = true;

    /// <summary>
    /// Checks that the field Data of the notice holds the full text meant for the data file.
    /// </summary>
    private void AssertNoticeHoldsTheTextForTheDataFile()
    {
        var notice = AssertOneNoticePinned(NoticeLevel.Critical);

        Assert.IsNotNull(notice.Data);
        Assert.AreEqual(Files.RefusedText, notice.Data);
        AssertTextHoldsTheRawData(notice.Data);
    }

    /// <summary>
    /// Checks that the text of a data file holds the exact raw data and its time.
    /// </summary>
    private void AssertTextHoldsTheRawData(string dataFileText)
    {
        var dataFile = JsonSerializer.Deserialize<ImportedData<string>>(dataFileText)!;

        Assert.AreEqual(RawData, Assert.ContainsSingle(dataFile.Data));

        if (Sleeper.CalledAtUtc is { } calledAtUtc)
        {
            Assert.IsInRange(calledAtUtc, DateTime.UtcNow, dataFile.Timestamp);
        }
        else
        {
            Assert.AreEqual(DataFileTimeUtc, dataFile.Timestamp);
        }
    }

    /// <summary>
    /// Checks that the data file holds the exact raw data and its time.
    /// </summary>
    private void AssertDataFileHoldsTheRawData() => AssertTextHoldsTheRawData(Files.OnlyText);

    /// <summary>
    /// Checks that the state holds the players call as a limited call with unsaved data.
    /// </summary>
    private void AssertLimitedCallHasUnsavedData()
    {
        var limitedCall = Assert.ContainsSingle(ApplicationState.LimitedCallsWithUnsavedData);

        Assert.AreEqual(PlayersCallerName, limitedCall.CallerName);
    }

    /// <summary>
    /// Sets an answer with a player whose NFL team is an empty text.
    /// </summary>
    private void SetAnswerWithUnmappablePlayer() => SetAnswer(CreateTextWithUnmappablePlayer());

    /// <summary>
    /// Returns an answer text with a player whose NFL team is an empty text.
    /// </summary>
    private string CreateTextWithUnmappablePlayer() =>
        SleeperAnswers.CreatePlayersText([CreatePlayer(NewPlayerExternalId, string.Empty)]);

    /// <summary>
    /// Puts three players in the database.
    /// </summary>
    private async Task StorePlayersAsync()
    {
        List<Player> players =
        [
            CreatePlayer(ChangedPlayerExternalId, nflTeamExternalId: null),
            CreatePlayer(UnchangedPlayerExternalId, nflTeamExternalId: null),
            CreatePlayer(MissingPlayerExternalId, nflTeamExternalId: null),
        ];

        var isSaved = await CreateSession().ServiceProvider.GetRequiredService<IDatabasePlayerService>()
            .SaveAllAsync(players, TestContext.CancellationToken);

        Assert.IsTrue(isSaved);
        _storedPlayers = await GetSavedPlayersAsync();
        Database.ForgetSavedExternalIds();
    }

    /// <summary>
    /// Sets an answer with a new, a changed and an unchanged player, and without one of the stored players.
    /// </summary>
    private void SetAnswerWithNewChangedAndUnchangedPlayers()
    {
        // Each new player gets another name, so the changed player differs from the stored one.
        _answerPlayers =
        [
            CreatePlayer(NewPlayerExternalId, nflTeamExternalId: null),
            CreatePlayer(ChangedPlayerExternalId, nflTeamExternalId: null),
            FindPlayer(_storedPlayers, UnchangedPlayerExternalId),
        ];

        SetAnswer(SleeperAnswers.CreatePlayersText(_answerPlayers));
    }

    /// <summary>
    /// Returns the only player with this ExternalId.
    /// </summary>
    private static Player FindPlayer(IReadOnlyList<Player> players, string externalId) =>
        players.Single(player => player.ExternalId == externalId);

    /// <summary>
    /// Checks that the new player is in the database.
    /// </summary>
    private async Task AssertNewPlayerAddedAsync()
    {
        var savedPlayer = FindPlayer(await GetSavedPlayersAsync(), NewPlayerExternalId);

        Assert.AreEqual(FindPlayer(_answerPlayers, NewPlayerExternalId).Name, savedPlayer.Name);
    }

    /// <summary>
    /// Checks that the changed player has its new values and its old Id.
    /// </summary>
    private async Task AssertChangedPlayerKeptItsIdAsync()
    {
        var savedPlayer = FindPlayer(await GetSavedPlayersAsync(), ChangedPlayerExternalId);

        Assert.AreEqual(FindPlayer(_answerPlayers, ChangedPlayerExternalId).Name, savedPlayer.Name);
        Assert.AreEqual(FindPlayer(_storedPlayers, ChangedPlayerExternalId).Id, savedPlayer.Id);
    }

    /// <summary>
    /// Checks that the unchanged player isn't part of the save.
    /// </summary>
    private async Task AssertUnchangedPlayerNotSavedAsync()
    {
        var savedPlayer = FindPlayer(await GetSavedPlayersAsync(), UnchangedPlayerExternalId);

        Assert.AreEqual(FindPlayer(_storedPlayers, UnchangedPlayerExternalId).Name, savedPlayer.Name);
        Assert.Contains(ChangedPlayerExternalId, Database.SavedExternalIds);
        Assert.DoesNotContain(UnchangedPlayerExternalId, Database.SavedExternalIds);
    }

    /// <summary>
    /// Checks that the stored player that isn't in the answer is still in the database.
    /// </summary>
    private async Task AssertPlayerMissingFromTheAnswerNotDeletedAsync()
    {
        var savedPlayer = FindPlayer(await GetSavedPlayersAsync(), MissingPlayerExternalId);

        Assert.AreEqual(FindPlayer(_storedPlayers, MissingPlayerExternalId).Id, savedPlayer.Id);
    }

    /// <summary>
    /// Makes the database give an error when the stored players are read.
    /// </summary>
    private void MakeStoredPlayersReadFail() => Database.MakeReadFail<Player>();

    /// <summary>
    /// Sets an answer with a player whose NFL team isn't in the database.
    /// </summary>
    private void SetAnswerWithUnknownNflTeam() =>
        SetAnswer(SleeperAnswers.CreatePlayersText([CreatePlayer(NewPlayerExternalId, UnknownNflTeam)]));

    /// <summary>
    /// Checks that the Error notice names the NFL team that isn't in the database.
    /// </summary>
    private void AssertErrorNamesTheNflTeam() =>
        Assert.Contains(UnknownNflTeam, AssertOneNoticePinned(NoticeLevel.Error).Message);

    /// <summary>
    /// Makes the database refuse to save players.
    /// </summary>
    private void MakePlayersSaveFail() => Database.MakeSaveFail<Player>();

    /// <summary>
    /// Makes the database refuse to save the last-call time.
    /// </summary>
    private void MakeLastCallTimeSaveFail() => Database.MakeSaveFail<LastApiCall>();

    /// <summary>
    /// Makes the state throw when the real limited-call register updates it.
    /// </summary>
    private void MakeStateUpdateFail() => StateStandIns.FailsOnUpdate = true;

    /// <summary>
    /// Makes the transaction give an error when it's completed.
    /// </summary>
    private void MakeTransactionFail() => TransactionListener.FailsOnComplete = true;

    /// <summary>
    /// Checks that the last-call time in the state is the time in the data file.
    /// </summary>
    private void AssertStateHoldsTheLastCallTime()
    {
        var lastApiCall = Assert.ContainsSingle(ApplicationState.LastApiCalls);

        Assert.AreEqual(PlayersCallerName, lastApiCall.CallerName);
        Assert.AreEqual(ReadDataFile().Timestamp, lastApiCall.CalledAtUtc);
    }

    /// <summary>
    /// Makes the disk refuse to delete the data file.
    /// </summary>
    private void MakeDataFileDeleteFail() => Files.RefusesDelete = true;

    /// <summary>
    /// Checks that the saved last-call time is the time in the data file.
    /// </summary>
    private async Task AssertLastCallTimeIsTheTimeInTheDataFileAsync()
    {
        var savedLastApiCall = Assert.ContainsSingle(await GetSavedLastApiCallsAsync());

        Assert.AreEqual(PlayersCallerName, savedLastApiCall.CallerName);
        Assert.AreEqual(DataFileTimeUtc, savedLastApiCall.CalledAtUtc);
    }

    /// <summary>
    /// Checks that both imports pinned an Error notice whose field Data holds the text of the data file.
    /// </summary>
    private void AssertErrorWithTheTextOfTheDataFilePinnedTwice()
    {
        Assert.HasCount(2, Notices);
        Assert.HasCount(
            2,
            Notices.Where(notice => notice.Severity == NoticeLevel.Error && notice.Data == BrokenDataFileText));
    }

    /// <summary>
    /// Checks that the broken data file still has the same text.
    /// </summary>
    private void AssertBrokenDataFileKept() => Assert.AreEqual(BrokenDataFileText, Files.OnlyText);

    /// <summary>
    /// Adds a data file with a player whose NFL team is an empty text.
    /// </summary>
    private void AddDataFileWithUnmappablePlayer() => AddDataFile(CreateTextWithUnmappablePlayer());

    /// <summary>
    /// Makes the database save players again.
    /// </summary>
    private void MakePlayersSaveWork() => Database.MakeSaveWork<Player>();

    /// <summary>
    /// Sets an answer with three players that arrives only when the test lets it.
    /// </summary>
    private void SetPlayersAnswerThatWaits() => SetAnswerThatWaits(CreatePlayersText());

    /// <summary>
    /// Sends the action that imports all players in two user sessions, without waiting for them.
    /// </summary>
    private void StartImportInTwoSessions()
    {
        _secondSession = CreateSession();
        _firstImport = ImportAllPlayersAsync();
        _secondImport = ImportAllPlayersAsync(_secondSession);
    }

    /// <summary>
    /// Checks that the second import hasn't started while the first one runs.
    /// </summary>
    private void AssertSecondImportWaits()
    {
        Assert.IsTrue(SpinWait.SpinUntil(() => Sleeper.CallCount > 0, MaximumWait));
        Assert.IsNotEmpty(ApplicationState.LastApiCalls);

        // An import that has started puts a last-call time in the state of its own session before its web call.
        Assert.IsEmpty(GetApplicationState(_secondSession).LastApiCalls);
        Assert.IsFalse(_secondImport.IsCompleted);
    }

    /// <summary>
    /// Lets the answer arrive and waits until both imports end.
    /// </summary>
    private async Task FinishBothImportsAsync()
    {
        Sleeper.ReleaseAnswer();

        await Task.WhenAll(_firstImport, _secondImport);
    }

    /// <summary>
    /// Makes the web call throw as if there is no internet.
    /// </summary>
    private void SetNoConnectionAnswer() => Sleeper.SetNoConnection();
}
