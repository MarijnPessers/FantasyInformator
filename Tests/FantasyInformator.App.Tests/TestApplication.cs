using FantasyInformator.Database.Settings;
using FantasyInformator.Service.Nflverse.Settings;
using FantasyInformator.Service.Sleeper.Settings;
using FantasyInformator.Shared.Settings;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.App.Tests;

/// <summary>
/// The whole application with made-up settings, which starts without a network.
/// </summary>
public sealed class TestApplication : WebApplicationFactory<Program>
{
    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Any environment other than Development, so the user secrets aren't read.
        _ = builder.UseEnvironment("TestEnvironment");
        _ = builder.UseSetting(
            $"{DatabaseSettings.SectionName}:{nameof(DatabaseSettings.ConnectionStringApp)}",
            "TestConnectionString");
        _ = builder.UseSetting(
            $"{NflverseSettings.SectionName}:{nameof(NflverseSettings.BaseUrl)}",
            "https://test.example/");
        _ = builder.UseSetting(
            $"{SleeperSettings.SectionName}:{nameof(SleeperSettings.BaseUrl)}",
            "https://test.example/");
        _ = builder.UseSetting(
            $"{SharedSettings.SectionName}:{nameof(SharedSettings.SleeperUsername)}",
            "TestUsername");
        _ = builder.ConfigureServices(services =>
            services.Configure<KeyManagementOptions>(options => options.XmlRepository = CreateEmptyKeyStorage()));
    }

    /// <summary>
    /// Makes a stand-in for the folder with the encryption keys, without keys.
    /// </summary>
    private static IXmlRepository CreateEmptyKeyStorage()
    {
        var keyStorage = Substitute.For<IXmlRepository>();
        _ = keyStorage.GetAllElements().Returns([]);

        return keyStorage;
    }
}
