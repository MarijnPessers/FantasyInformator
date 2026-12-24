using Bunit;
using FantasyInformator.App.Circuits;
using FantasyInformator.App.Components.Errors;
using FantasyInformator.App.Resources;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.App.Tests.Components.Errors;

/// <summary>
/// Tests <see cref="FrontEndError"/>.
/// </summary>
[TestClass]
public class FrontEndErrorTests
{
    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component, with a circuit that has not opened.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _context = new BunitContext();
        _ = _context.Services.AddSingleton<CircuitIdHandler>();
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the error shows without a circuit ID.
    /// </summary>
    [TestMethod]
    public void Render_ShouldHideCircuitId_WhenCircuitHasNotOpened()
    {
        var component = _context.Render<FrontEndError>();

        Assert.AreEqual(Texts.FrontEndErrorHeader, component.Find("h1").TextContent);
        Assert.IsEmpty(component.FindAll("code"));
    }
}
