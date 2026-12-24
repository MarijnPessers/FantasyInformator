using Bunit;
using FantasyInformator.App.Components.Pages;

namespace FantasyInformator.App.Tests.Components.Pages;

/// <summary>
/// Tests <see cref="Dummy"/>.
/// </summary>
[TestClass]
public class DummyTests
{
    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _context = new BunitContext();

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the title holds the given number.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowNumber_WhenNumberIsGiven()
    {
        var component = _context.Render<Dummy>(x => x.Add(y => y.Number, 42));

        Assert.AreEqual("Dummy 42", component.Find("h1").TextContent);
    }
}
