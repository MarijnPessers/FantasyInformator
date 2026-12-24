using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.App.Tests;

/// <summary>
/// Tests the start of the application.
/// </summary>
[TestClass]
public class ProgramTests
{
    private TestApplication _application = null!;

    /// <summary>
    /// Makes the application, which starts when a test first uses its services.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _application = new TestApplication();

    /// <summary>
    /// Stops the application.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _application.DisposeAsync();

    /// <summary>
    /// Checks that the started application has the address of a page.
    /// </summary>
    [TestMethod]
    public void Main_ShouldMapThePages_WhenApplicationStarts()
    {
        var addresses = _application.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Select(endpoint => endpoint.RoutePattern.RawText)
            .ToList();

        Assert.Contains("/unsaved-data/{CallerName}", addresses);
    }
}
