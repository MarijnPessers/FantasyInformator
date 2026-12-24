using FantasyInformator.App.Extensions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSubstitute;

namespace FantasyInformator.App.Tests.Extensions;

/// <summary>
/// Tests the HTTP pipeline.
/// </summary>
[TestClass]
public class WebApplicationExtensionsTests
{
    private const string HttpsOnlyForThirtyDays = "max-age=2592000";

    /// <summary>
    /// Checks that the answer tells the browser to use only HTTPS for 30 days.
    /// </summary>
    [TestMethod]
    public async Task UseHttpPipeline_ShouldRequireHttps_WhenNotInDevelopment()
    {
        var httpsHeader = await GetHttpsHeaderAsync(Environments.Production);

        Assert.AreEqual(HttpsOnlyForThirtyDays, httpsHeader);
    }

    /// <summary>
    /// Checks that the answer doesn't tell the browser to use only HTTPS.
    /// </summary>
    [TestMethod]
    public async Task UseHttpPipeline_ShouldNotRequireHttps_WhenInDevelopment()
    {
        var httpsHeader = await GetHttpsHeaderAsync(Environments.Development);

        Assert.AreEqual(string.Empty, httpsHeader);
    }

    /// <summary>
    /// Sends a request through the pipeline and returns the header of the answer that requires HTTPS.
    /// </summary>
    private static async Task<string> GetHttpsHeaderAsync(string environmentName)
    {
        await using var app = CreateApp(environmentName);
        app.UseHttpPipeline();
        var pipeline = ((IApplicationBuilder)app).Build();
        var httpContext = CreateHttpContext(app.Services);

        await pipeline(httpContext);

        return httpContext.Response.Headers.StrictTransportSecurity.ToString();
    }

    /// <summary>
    /// Makes an app with a stand-in server and stand-in antiforgery.
    /// </summary>
    private static WebApplication CreateApp(string environmentName)
    {
        var server = Substitute.For<IServer>();
        _ = server.Features.Returns(new FeatureCollection());
        var builder = WebApplication.CreateEmptyBuilder(new() { EnvironmentName = environmentName });
        _ = builder.Services.AddSingleton(server);
        _ = builder.Services.AddSingleton(Substitute.For<IAntiforgery>());

        return builder.Build();
    }

    /// <summary>
    /// Makes an HTTPS request to a made-up host.
    /// </summary>
    private static DefaultHttpContext CreateHttpContext(IServiceProvider services)
    {
        var httpContext = new DefaultHttpContext { RequestServices = services };
        httpContext.Request.Method = HttpMethods.Get;
        httpContext.Request.Scheme = Uri.UriSchemeHttps;
        httpContext.Request.Host = new HostString("test.example");

        return httpContext;
    }
}
