using FantasyInformator.Database.Services.Nfl;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.State.Store;
using FantasyInformator.Tests.StandIns;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.Tests.Flows;

/// <summary>
/// Tests the import of the season, an ordinary call, from the action to the database.
/// </summary>
[TestClass]
public sealed class ImportSeasonActionTests : FlowTests
{
    private const int AnswerSeasonYear = 2002;

    private const int AnswerCurrentWeek = 3;

    /// <summary>
    /// Checks that an ordinary call saves its last-call time too, and writes no data file.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldSaveTheSeasonAndTheLastCallTime_WhenSleeperAnswers()
    {
        SetSeasonAnswer();

        await ImportSeasonAsync();

        await AssertSeasonSavedAsync();
        await AssertLastCallTimeSavedAsync();
        AssertNoDataFileWritten();
        AssertNoNoticePinned();
    }

    /// <summary>
    /// Checks that an ordinary call may be made again right away.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldCallSleeperAgain_WhenTheLastCallWasJustMade()
    {
        SetSeasonAnswer();

        await ImportSeasonAsync();
        await ImportSeasonAsync();

        AssertSleeperCalledTwice();
        AssertNoNoticePinned();
    }

    /// <summary>
    /// Checks that an answer outside the 200 range saves no season, and the last-call time is still saved.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldPinErrorAndSaveTheLastCallTime_WhenSleeperAnswersOutsideThe200Range()
    {
        SetFailedStatusAnswer();

        await ImportSeasonAsync();

        AssertErrorPinned();
        await AssertSeasonNotSavedAsync();
        await AssertLastCallTimeSavedAsync();
    }

    /// <summary>
    /// Checks that nothing is saved when the call times out.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldPinWarningAndSaveNothing_WhenSleeperDoesNotAnswerInTime()
    {
        SetTimeoutAnswer();

        await ImportSeasonAsync();

        AssertWarningPinned();
        await AssertSeasonNotSavedAsync();
        await AssertLastCallTimeNotSavedAsync();
    }

    /// <summary>
    /// Checks that nothing is saved, and no data file is written, when the answer can't be read as JSON.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldPinErrorAndSaveNothing_WhenTheAnswerCannotBeRead()
    {
        SetBrokenAnswer();

        await ImportSeasonAsync();

        AssertErrorPinned();
        await AssertSeasonNotSavedAsync();
        await AssertLastCallTimeNotSavedAsync();
        AssertNoDataFileWritten();
    }

    /// <summary>
    /// Checks that the whole save is undone when the season can't be saved.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAction_ShouldPinErrorsAndUndoTheSave_WhenTheSeasonCannotBeSaved()
    {
        SetSeasonAnswer();
        MakeSeasonSaveFail();

        await ImportSeasonAsync();

        AssertFailureAndImportNotSavedPinned();
        AssertTransactionUndone();
        await AssertLastCallTimeNotSavedAsync();
    }

    /// <summary>
    /// Sets an answer with a season that isn't in the database.
    /// </summary>
    private void SetSeasonAnswer() =>
        SetAnswer(SleeperAnswers.CreateSeasonText(
            new Season { Year = AnswerSeasonYear, CurrentWeek = AnswerCurrentWeek }));

    /// <summary>
    /// Sends the action that imports the season.
    /// </summary>
    private Task ImportSeasonAsync() =>
        Session.ServiceProvider.GetRequiredService<ISender<ClientPipeline>>()
            .Send(new SeasonState.ImportSeasonAction(), TestContext.CancellationToken)
            .AsTask();

    /// <summary>
    /// Checks that the season in the answer is in the database.
    /// </summary>
    private async Task AssertSeasonSavedAsync()
    {
        var savedSeasons = await GetSavedSeasonsAsync();
        var savedSeason = savedSeasons.Single(season => season.Year == AnswerSeasonYear);

        Assert.AreEqual(AnswerCurrentWeek, savedSeason.CurrentWeek);
    }

    /// <summary>
    /// Returns the seasons in the database.
    /// </summary>
    private async Task<IReadOnlyList<Season>> GetSavedSeasonsAsync()
    {
        var seasons = await CreateSession().ServiceProvider.GetRequiredService<ISeasonService>()
            .GetAllAsync(TestContext.CancellationToken);

        return [.. seasons!];
    }

    /// <summary>
    /// Checks that no data file was ever written.
    /// </summary>
    private void AssertNoDataFileWritten() => Assert.IsFalse(Files.IsEverWritten);

    /// <summary>
    /// Checks that two web calls are made.
    /// </summary>
    private void AssertSleeperCalledTwice() => Assert.AreEqual(2, Sleeper.CallCount);

    /// <summary>
    /// Checks that the database still holds only the season it started with.
    /// </summary>
    private async Task AssertSeasonNotSavedAsync()
    {
        var savedSeason = Assert.ContainsSingle(await GetSavedSeasonsAsync());

        Assert.AreEqual(StoredSeasonYear, savedSeason.Year);
    }

    /// <summary>
    /// Makes the database refuse to save the season.
    /// </summary>
    private void MakeSeasonSaveFail() => Database.MakeSaveFail<Season>();
}
