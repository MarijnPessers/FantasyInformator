using System.Globalization;
using System.Runtime.CompilerServices;
using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.App.Components.Pages;
using FantasyInformator.App.ExternalData;
using FantasyInformator.App.Resources;
using FantasyInformator.Domain.Administration;
using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Pages;

/// <summary>
/// Tests <see cref="ImportExternalData"/>.
/// </summary>
[TestClass]
public class ImportExternalDataTests
{
    private const string NoLeague = "";

    private BunitContext _context = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _context = new BunitContext();
        _ = _context.Services.AddSingleton<LimitedCallerNames>();
        _store = _context.AddStore(Substitute.For<ISender<ClientPipeline>>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that a message shows instead of an import call.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowMessage_WhenImportCallIsUnknown()
    {
        var component = RenderPage("TestCallerName");

        Assert.AreEqual(Texts.ImportUnknownMessage, component.Find("p").TextContent);
        Assert.IsEmpty(component.FindAll("section"));
    }

    /// <summary>
    /// Checks that the data name, source, address and tables of the import call show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowImportCall_WhenImportCallIsKnown()
    {
        var importCall = ImportCalls.Players;

        var component = RenderPage(importCall.CallerName);

        Assert.AreEqual(importCall.DataName, component.Find("h2").TextContent.Trim());
        Assert.AreEqual(importCall.ApiCallExample, component.Find("code").TextContent);
        Assert.Contains(importCall.Source, component.FindAll("dd").Select(x => x.TextContent).ToList());
        Assert.AreSequenceEqual(importCall.Tables, [.. component.FindAll("li").Select(x => x.TextContent)]);
    }

    /// <summary>
    /// Checks that the button that imports the season shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowImportSeasonButton_WhenImportCallIsSeason()
    {
        var component = RenderPage(ImportCalls.Season.CallerName);

        Assert.HasCount(1, component.FindComponents<ImportSeasonButton>());
    }

    /// <summary>
    /// Checks that the button that imports the season does not show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldHideImportSeasonButton_WhenImportCallIsNotSeason()
    {
        var component = RenderPage(ImportCalls.Players.CallerName);

        Assert.IsEmpty(component.FindComponents<ImportSeasonButton>());
    }

    /// <summary>
    /// Checks that the received time and the age show as unknown.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowUnknownTime_WhenCallWasNeverMade()
    {
        var component = RenderPage(ImportCalls.Season.CallerName);

        var values = component.FindAll("dd");
        Assert.AreEqual(Texts.ImportTimeUnknown, values[0].TextContent.Trim());
        Assert.AreEqual(Texts.ImportTimeUnknown, values[1].TextContent.Trim());
        Assert.IsEmpty(component.FindComponents<ReloadLabel>());
    }

    /// <summary>
    /// Checks that the received time and the age of the last call show.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowLastCall_WhenCallWasMadeAsync()
    {
        var calledAtUtc = DateTime.UtcNow.AddDays(-2);
        await AddLastCallAsync(ImportCalls.Season.CallerName, NoLeague, calledAtUtc);

        var component = RenderPage(ImportCalls.Season.CallerName);

        var values = component.FindAll("dd");
        Assert.AreEqual(
            calledAtUtc.ToLocalTime().ToString("d MMMM yyyy, HH:mm", CultureInfo.InvariantCulture),
            values[0].TextContent.Trim());
        Assert.Contains("2 days", values[1].TextContent);
    }

    /// <summary>
    /// Checks that the last call of each league shows.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowLastCallPerLeague_WhenCallIsMadePerLeagueInstanceAsync()
    {
        var callerName = ImportCalls.LeagueUsers.CallerName;
        List<string> leagues = ["TestLeague1", "TestLeague2", "TestLeague3"];

        foreach (var league in leagues)
        {
            await AddLastCallAsync(callerName, league, DateTime.UtcNow);
        }

        var component = RenderPage(callerName);

        Assert.AreSequenceEqual(
            leagues,
            [.. component.FindAll("tbody td:first-child").Select(x => x.TextContent)]);
    }

    /// <summary>
    /// Checks that the label tells that it is too soon to reload.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowTooSoon_WhenMinimumTimeHasNotPassedAsync()
    {
        LoadLimitedCalls();
        await AddLastCallAsync(ImportCalls.Players.CallerName, NoLeague, DateTime.UtcNow);

        var component = RenderPage(ImportCalls.Players.CallerName);

        Assert.IsFalse(component.FindComponent<ReloadLabel>().Instance.CanReload);
    }

    /// <summary>
    /// Checks that an unknown import call isn't made per league instance.
    /// </summary>
    [TestMethod]
    public void IsMadePerLeagueInstance_ShouldBeFalse_WhenImportCallIsUnknown()
    {
        var component = RenderPage("TestCallerName");

        Assert.IsFalse(GetIsMadePerLeagueInstance(component.Instance));
    }

    /// <summary>
    /// Loads the assembly that holds the limited calls, so they can be found.
    /// </summary>
    private static void LoadLimitedCalls() =>
        _ = typeof(IPlayerService).Assembly.GetTypes();

    /// <summary>
    /// Renders the page about one import call.
    /// </summary>
    private IRenderedComponent<ImportExternalData> RenderPage(string callerName) =>
        _context.Render<ImportExternalData>(x => x.Add(y => y.CallerName, callerName));

    /// <summary>
    /// Puts the last-call time of an API call in the state.
    /// </summary>
    private async Task AddLastCallAsync(string callerName, string leagueInstanceExternalId, DateTime calledAtUtc)
    {
        var lastApiCall = new LastApiCall
        {
            CallerName = callerName,
            LeagueInstanceExternalId = leagueInstanceExternalId,
            CalledAtUtc = calledAtUtc,
        };

        await new ApplicationState.UpdateLastApiCallsHandler(_store).Handle(
            new ApplicationState.UpdateLastApiCallsAction(lastApiCall),
            TestContext.CancellationToken);
    }

    /// <summary>
    /// Returns the private property IsMadePerLeagueInstance, which the page doesn't read for an unknown import call.
    /// </summary>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_IsMadePerLeagueInstance")]
    private static extern bool GetIsMadePerLeagueInstance(ImportExternalData importExternalData);
}
