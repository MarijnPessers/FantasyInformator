using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="ImportSeasonButton"/>.
/// </summary>
[TestClass]
public class ImportSeasonButtonTests
{
    private BunitContext _context = null!;
    private ISender<ClientPipeline> _sender = null!;

    /// <summary>
    /// Makes the context that renders the component, with a stand-in sender.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _sender = Substitute.For<ISender<ClientPipeline>>();
        _context = new BunitContext();
        _ = _context.Services.AddSingleton(_sender);
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that a click sends the action that imports the season.
    /// </summary>
    [TestMethod]
    public async Task ImportSeasonAsync_ShouldSendImportSeasonAction_WhenClickedAsync()
    {
        var component = _context.Render<ImportSeasonButton>();

        await component.Find("button").ClickAsync(new MouseEventArgs());

        await _sender.Received(1).Send(Arg.Any<SeasonState.ImportSeasonAction>(), Arg.Any<CancellationToken>());
    }
}
