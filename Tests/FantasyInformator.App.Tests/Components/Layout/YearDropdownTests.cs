using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.State.Store;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="YearDropdown"/>.
/// </summary>
[TestClass]
public class YearDropdownTests
{
    private BunitContext _context = null!;
    private ISender<ClientPipeline> _sender = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store and a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _context = new BunitContext();
        _store = _context.AddStore(_sender);
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the years of all seasons show, the highest first.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowYearsFromHighToLow_WhenThereAreSeasonsAsync()
    {
        await LoadSeasonsAsync();

        var component = _context.Render<YearDropdown>();

        Assert.AreSequenceEqual(
            ["2003", "2002", "2001"],
            component.FindAll("option").Select(x => x.TextContent).ToList());
    }

    /// <summary>
    /// Checks that nothing shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowNothing_WhenThereAreNoSeasons()
    {
        var component = _context.Render<YearDropdown>();

        Assert.AreEqual(string.Empty, component.Markup.Trim());
    }

    /// <summary>
    /// Checks that picking a year sends the action that changes the year.
    /// </summary>
    [TestMethod]
    public async Task ChangeYearAsync_ShouldSendChangeYearAction_WhenYearIsPickedAsync()
    {
        await LoadSeasonsAsync();
        var component = _context.Render<YearDropdown>();

        await component.Find("select").ChangeAsync("2002");

        await _sender.Received(1).Send(
            Arg.Is<SeasonState.ChangeYearAction>(action => action.Year == 2002),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Checks that an empty choice sends no action.
    /// </summary>
    [TestMethod]
    public async Task ChangeYearAsync_ShouldSendNoAction_WhenChoiceIsEmptyAsync()
    {
        await LoadSeasonsAsync();
        var component = _context.Render<YearDropdown>();

        await component.Find("select").ChangeAsync(string.Empty);

        await _sender.DidNotReceive().Send(
            Arg.Any<SeasonState.ChangeYearAction>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Puts three seasons in the state.
    /// </summary>
    private async Task LoadSeasonsAsync()
    {
        List<Season> seasons = [new() { Year = 2002 }, new() { Year = 2003 }, new() { Year = 2001 }];
        var seasonLogic = Substitute.For<ISeasonLogic>();
        _ = seasonLogic.GetAllSeasonsAsync(Arg.Any<CancellationToken>()).Returns(seasons);

        await new SeasonState.LoadAllSeasonsHandler(_store, seasonLogic).Handle(
            new SeasonState.LoadAllSeasonsAction(),
            TestContext.CancellationToken);
    }
}
