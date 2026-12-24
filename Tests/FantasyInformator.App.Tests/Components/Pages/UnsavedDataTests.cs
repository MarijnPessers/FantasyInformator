using System.Globalization;
using System.Runtime.CompilerServices;
using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.App.Components.Pages;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Store;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Pages;

/// <summary>
/// Tests <see cref="UnsavedData"/>.
/// </summary>
[TestClass]
public class UnsavedDataTests
{
    private const string FilePath = "TestFolder/TestFile.json";
    private const string UnknownCallerName = "TestCallerName";

    private BunitContext _context = null!;
    private IStore _store = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Makes the context that renders the component, with the store and a stand-in data file.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var limitedCallDataFile = Substitute.For<ILimitedCallDataFile>();
        _ = limitedCallDataFile.GetPath(Arg.Any<string>()).Returns(FilePath);
        _context = new BunitContext();
        _ = _context.Services.AddSingleton<LimitedCallerNames>();
        _ = _context.Services.AddSingleton(limitedCallDataFile);
        _ = _context.Services.AddSingleton(Substitute.For<INoticeBoard>());
        _store = _context.AddStore(Substitute.For<ISender<ClientPipeline>>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the data name, load instruction and minimum time of the limited call show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowLimitedCall_WhenLimitedCallIsKnown()
    {
        var component = RenderPage(TestLimitedCallService.CallerName);

        Assert.AreEqual(TestLimitedCallService.DataName, component.Find("h2").TextContent.Trim());
        Assert.AreEqual(TestLimitedCallService.LoadInstruction, component.Find("section p").TextContent);
        Assert.AreEqual("1 day", component.FindAll("dd")[2].TextContent);
    }

    /// <summary>
    /// Checks that the caller name shows as title, without a load instruction.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowCallerName_WhenLimitedCallIsUnknown()
    {
        var component = RenderPage(UnknownCallerName);

        Assert.AreEqual(UnknownCallerName, component.Find("h2").TextContent.Trim());
        Assert.IsEmpty(component.FindAll("section p"));
    }

    /// <summary>
    /// Checks that the received time and the age of the unsaved data show, and that the data can be reloaded.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowReceivedTimeAndAge_WhenThereIsUnsavedDataAsync()
    {
        var receivedAtUtc = DateTime.UtcNow.AddDays(-2);
        await new ApplicationState.UpdateLimitedCallsWithUnsavedDataHandler(_store).Handle(
            new ApplicationState.UpdateLimitedCallsWithUnsavedDataAction(
                TestLimitedCallService.CallerName,
                receivedAtUtc,
                IsSaved: false),
            TestContext.CancellationToken);

        var component = RenderPage(TestLimitedCallService.CallerName);

        var values = component.FindAll("dd");
        Assert.AreEqual(
            receivedAtUtc.ToLocalTime().ToString("d MMMM yyyy, HH:mm", CultureInfo.InvariantCulture),
            values[0].TextContent);
        Assert.Contains("2 days", values[1].TextContent);
        Assert.IsTrue(component.FindComponent<ReloadLabel>().Instance.CanReload);
    }

    /// <summary>
    /// Checks that the received time and the age show as unknown.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowUnknownTime_WhenThereIsNoUnsavedData()
    {
        var component = RenderPage(TestLimitedCallService.CallerName);

        var values = component.FindAll("dd");
        Assert.AreEqual(Texts.UnsavedDataTimeUnknown, values[0].TextContent);
        Assert.AreEqual(Texts.UnsavedDataTimeUnknown, values[1].TextContent.Trim());
        Assert.IsEmpty(component.FindComponents<ReloadLabel>());
    }

    /// <summary>
    /// Checks that the path of the data file shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowFileLocation_WhenRendered()
    {
        var component = RenderPage(TestLimitedCallService.CallerName);

        Assert.AreEqual(FilePath, component.Find("code").TextContent);
    }

    /// <summary>
    /// Checks that the data of an unknown limited call can't be reloaded.
    /// </summary>
    [TestMethod]
    public void CanReload_ShouldBeFalse_WhenLimitedCallIsUnknown()
    {
        var component = RenderPage(UnknownCallerName);

        Assert.IsFalse(GetCanReload(component.Instance));
    }

    /// <summary>
    /// Renders the page about the unsaved data of one limited call.
    /// </summary>
    private IRenderedComponent<UnsavedData> RenderPage(string callerName) =>
        _context.Render<UnsavedData>(x => x.Add(y => y.CallerName, callerName));

    /// <summary>
    /// Returns the private property CanReload, which the page doesn't read for an unknown limited call.
    /// </summary>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_CanReload")]
    private static extern bool GetCanReload(UnsavedData unsavedData);
}
