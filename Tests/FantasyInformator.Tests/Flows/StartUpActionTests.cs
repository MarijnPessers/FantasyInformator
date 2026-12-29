using FantasyInformator.State.Store;
using FantasyInformator.Tests.StandIns;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.Tests.Flows;

/// <summary>
/// Tests the start of the application: loading the last-call times and finding unsaved data.
/// </summary>
[TestClass]
public sealed class StartUpActionTests : FlowTests
{
    private const string FirstLeagueExternalId = "TestLeague1";

    private const string SecondLeagueExternalId = "TestLeague2";

    private static readonly DateTime FirstTimeUtc = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);

    private static readonly DateTime SecondTimeUtc = new(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc);

    /// <summary>
    /// Checks that the last-call times of a limited call and an ordinary call are loaded into the state.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldLoadTheLastCallTimes_WhenTheDatabaseAnswers()
    {
        await StoreLastCallTimesAsync();

        await StartUpAsync();

        AssertStateHoldsTheLastCallTimes();
    }

    /// <summary>
    /// Checks that a call for two leagues gets two last-call times in the state.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldLoadALastCallTimePerLeague_WhenACallIsMadeForTwoLeagues()
    {
        await StoreLastCallTimeOfTwoLeaguesAsync();

        await StartUpAsync();

        AssertStateHoldsTheLastCallTimeOfBothLeagues();
    }

    /// <summary>
    /// Checks that a data file is reported and its call marked as having unsaved data.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldPinWarningAndMarkTheUnsavedData_WhenThereIsADataFile()
    {
        AddDataFile();

        await StartUpAsync();

        AssertWarningPinned();
        AssertUnsavedDataHasTheTimeInTheDataFile();
    }

    /// <summary>
    /// Checks that a data file that can't be read is reported too, without its time.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldPinWarningAndMarkTheUnsavedDataWithoutATime_WhenTheDataFileIsBroken()
    {
        AddBrokenDataFile();

        await StartUpAsync();

        AssertWarningPinned();
        AssertUnsavedDataHasNoTime();
    }

    /// <summary>
    /// Checks that nothing is reported when there is no data file.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldPinNoNotice_WhenThereIsNoDataFile()
    {
        await StartUpAsync();

        AssertNoUnsavedData();
        AssertNoNoticePinned();
    }

    /// <summary>
    /// Checks that the start stops when the database doesn't answer.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldLoadNothing_WhenTheDatabaseDoesNotAnswer()
    {
        await StoreLastCallTimesAsync();
        AddDataFile();
        MakeDatabaseWakeUpFail();

        await StartUpAsync();

        AssertStateHoldsNoLastCallTimes();
        AssertNoUnsavedData();
    }

    /// <summary>
    /// Checks that a data file is still marked as unsaved data when the last-call times can't be loaded.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldPinCriticalAndStillMarkTheUnsavedData_WhenTheLastCallTimesCannotBeLoaded()
    {
        await StoreLastCallTimesAsync();
        AddDataFile();
        MakeLastCallTimeLoadFail();

        await StartUpAsync();

        AssertCriticalPinnedAndApplicationBroken();
        AssertStateHoldsNoLastCallTimes();
        AssertUnsavedDataHasTheTimeInTheDataFile();
    }

    /// <summary>
    /// Checks that the import after the start saves the data file that the start found.
    /// </summary>
    [TestMethod]
    public async Task StartUpAction_ShouldLeaveTheDataFileForTheNextImport_WhenThereIsADataFile()
    {
        AddDataFile();

        await StartUpAsync();
        await ImportAllPlayersAsync();

        await AssertPlayersSavedAsync();
        AssertNoDataFile();
        AssertNoUnsavedData();
    }

    /// <summary>
    /// Puts the last-call times of the limited call and the ordinary call of the test service in the database.
    /// </summary>
    private async Task StoreLastCallTimesAsync()
    {
        await StoreLastCallTimeAsync(TestCallService.LimitedCallerName, string.Empty, FirstTimeUtc);
        await StoreLastCallTimeAsync(TestCallService.OrdinaryCallerName, string.Empty, SecondTimeUtc);
    }

    /// <summary>
    /// Sends the action that starts the application.
    /// </summary>
    private Task StartUpAsync() =>
        Session.ServiceProvider.GetRequiredService<ISender<ClientPipeline>>()
            .Send(new DatabaseState.StartUpAction(), TestContext.CancellationToken)
            .AsTask();

    /// <summary>
    /// Checks that the state holds both last-call times.
    /// </summary>
    private void AssertStateHoldsTheLastCallTimes()
    {
        Assert.HasCount(2, ApplicationState.LastApiCalls);
        AssertStateHoldsLastCallTime(TestCallService.LimitedCallerName, string.Empty, FirstTimeUtc);
        AssertStateHoldsLastCallTime(TestCallService.OrdinaryCallerName, string.Empty, SecondTimeUtc);
    }

    /// <summary>
    /// Checks that the state holds this last-call time for the caller name and league.
    /// </summary>
    private void AssertStateHoldsLastCallTime(
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc)
    {
        var lastApiCall = Assert.ContainsSingle(ApplicationState.LastApiCalls.Where(lastApiCall =>
            lastApiCall.CallerName == callerName
            && lastApiCall.LeagueInstanceExternalId == leagueInstanceExternalId));

        Assert.AreEqual(calledAtUtc, lastApiCall.CalledAtUtc);
    }

    /// <summary>
    /// Puts the last-call times of one call of the test service, made for two leagues, in the database.
    /// </summary>
    private async Task StoreLastCallTimeOfTwoLeaguesAsync()
    {
        await StoreLastCallTimeAsync(TestCallService.OrdinaryCallerName, FirstLeagueExternalId, FirstTimeUtc);
        await StoreLastCallTimeAsync(TestCallService.OrdinaryCallerName, SecondLeagueExternalId, SecondTimeUtc);
    }

    /// <summary>
    /// Checks that the state holds the last-call time of each league.
    /// </summary>
    private void AssertStateHoldsTheLastCallTimeOfBothLeagues()
    {
        Assert.HasCount(2, ApplicationState.LastApiCalls);
        AssertStateHoldsLastCallTime(TestCallService.OrdinaryCallerName, FirstLeagueExternalId, FirstTimeUtc);
        AssertStateHoldsLastCallTime(TestCallService.OrdinaryCallerName, SecondLeagueExternalId, SecondTimeUtc);
    }

    /// <summary>
    /// Checks that the state holds the unsaved data with the time in the data file.
    /// </summary>
    private void AssertUnsavedDataHasTheTimeInTheDataFile()
    {
        var limitedCall = Assert.ContainsSingle(ApplicationState.LimitedCallsWithUnsavedData);

        Assert.AreEqual(PlayersCallerName, limitedCall.CallerName);
        Assert.AreEqual(DataFileTimeUtc, limitedCall.ReceivedAtUtc);
    }

    /// <summary>
    /// Checks that the state holds the unsaved data without a time.
    /// </summary>
    private void AssertUnsavedDataHasNoTime()
    {
        var limitedCall = Assert.ContainsSingle(ApplicationState.LimitedCallsWithUnsavedData);

        Assert.AreEqual(PlayersCallerName, limitedCall.CallerName);
        Assert.IsNull(limitedCall.ReceivedAtUtc);
    }

    /// <summary>
    /// Makes the wake-up return false.
    /// </summary>
    private void MakeDatabaseWakeUpFail() =>
        _ = DatabaseWakeUpService.WakeUpAsync(Arg.Any<CancellationToken>()).Returns(false);

    /// <summary>
    /// Checks that the state holds no last-call times.
    /// </summary>
    private void AssertStateHoldsNoLastCallTimes() => Assert.IsEmpty(ApplicationState.LastApiCalls);
}
