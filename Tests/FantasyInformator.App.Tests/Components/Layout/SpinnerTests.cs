using System.Runtime.CompilerServices;
using Bunit;
using FantasyInformator.App.Components.Layout;
using FantasyInformator.App.Resources;
using FantasyInformator.State.Store;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;
using TestContext = Microsoft.VisualStudio.TestTools.UnitTesting.TestContext;

namespace FantasyInformator.App.Tests.Components.Layout;

/// <summary>
/// Tests <see cref="Spinner"/>.
/// </summary>
[TestClass]
public class SpinnerTests
{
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
        _store = _context.AddStore(Substitute.For<ISender<ClientPipeline>>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the message of the shown spinner shows.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowMessage_WhenSpinnerIsShownAsync()
    {
        await StartSpinnerAsync("TestMessage");

        var component = _context.Render<Spinner>();

        Assert.AreEqual("TestMessage", component.Find("p").TextContent);
    }

    /// <summary>
    /// Checks that the default message shows.
    /// </summary>
    [TestMethod]
    public async Task Render_ShouldShowDefaultMessage_WhenShownSpinnerHasNoMessageAsync()
    {
        await StartSpinnerAsync(message: null);

        var component = _context.Render<Spinner>();

        Assert.AreEqual(Texts.DefaultSpinnerMessage, component.Find("p").TextContent);
    }

    /// <summary>
    /// Checks that nothing shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowNothing_WhenNoSpinnerIsShown()
    {
        var component = _context.Render<Spinner>();

        Assert.AreEqual(string.Empty, component.Markup.Trim());
    }

    /// <summary>
    /// Checks that the message is the default message.
    /// </summary>
    [TestMethod]
    public void SpinnerMessage_ShouldBeDefaultMessage_WhenNoSpinnerIsShown()
    {
        var component = _context.Render<Spinner>();

        Assert.AreEqual(Texts.DefaultSpinnerMessage, GetSpinnerMessage(component.Instance));
    }

    /// <summary>
    /// Puts a started spinner in the state.
    /// </summary>
    private async Task StartSpinnerAsync(string? message) =>
        await new SpinnerState.SpinnerStartHandler(_store).Handle(
            new SpinnerState.SpinnerStartAction(Guid.NewGuid(), message),
            TestContext.CancellationToken);

    /// <summary>
    /// Returns the private property SpinnerMessage, which the component doesn't read when no spinner is shown.
    /// </summary>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_SpinnerMessage")]
    private static extern string GetSpinnerMessage(Spinner spinner);
}
