using FantasyInformator.App.Circuits;
using FantasyInformator.App.Extensions;
using FantasyInformator.App.Settings;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FantasyInformator.App.Tests.Extensions;

/// <summary>
/// Tests the registration of the services and settings.
/// </summary>
[TestClass]
public class WebApplicationBuilderExtensionsTests
{
    private const string MinimumLogLevelKey = "Serilog:MinimumLevel:Default";
    private const string DisplayLevelKey = "App:DisplayLevel";

    private WebApplicationBuilder _builder = null!;

    /// <summary>
    /// Makes a builder without services and settings of its own.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _builder = WebApplication.CreateEmptyBuilder(new());

    /// <summary>
    /// Checks that only messages from the minimum level in the settings are logged.
    /// </summary>
    [TestMethod]
    public void AddSerilog_ShouldLogFromTheMinimumLevel_WhenMinimumLevelIsSet()
    {
        _ = _builder.Configuration.AddInMemoryCollection([new(MinimumLogLevelKey, "Error")]);

        _builder.AddSerilog();

        using var serviceProvider = _builder.Services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("TestCategory");
        Assert.IsFalse(logger.IsEnabled(LogLevel.Warning));
        Assert.IsTrue(logger.IsEnabled(LogLevel.Error));
    }

    /// <summary>
    /// Checks that the circuit handler and the circuit ID handler are the same instance within one scope.
    /// </summary>
    [TestMethod]
    public void AddBlazor_ShouldRegisterOneCircuitIdHandler_WhenCalled()
    {
        _builder.AddBlazor();

        using var serviceProvider = _builder.Services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();
        Assert.AreSame(
            scope.ServiceProvider.GetRequiredService<CircuitIdHandler>(),
            scope.ServiceProvider.GetRequiredService<CircuitHandler>());
    }

    /// <summary>
    /// Checks that the display level comes from the settings.
    /// </summary>
    [TestMethod]
    public void AddAppOptions_ShouldReadTheDisplayLevel_WhenDisplayLevelIsSet()
    {
        _ = _builder.Configuration.AddInMemoryCollection([new(DisplayLevelKey, nameof(NoticeLevel.Critical))]);

        _builder.AddAppOptions();

        using var serviceProvider = _builder.Services.BuildServiceProvider();
        var settings = serviceProvider.GetRequiredService<IOptions<AppSettings>>().Value;
        Assert.AreEqual(NoticeLevel.Critical, settings.DisplayLevel);
    }

    /// <summary>
    /// Checks that the notice board is registered once per scope.
    /// </summary>
    [TestMethod]
    public void AddStateServices_ShouldRegisterTheNoticeBoard_WhenCalled()
    {
        _builder.AddStateServices();

        var descriptor = _builder.Services.Single(service => service.ServiceType == typeof(INoticeBoard));
        Assert.AreEqual(ServiceLifetime.Scoped, descriptor.Lifetime);
    }
}
