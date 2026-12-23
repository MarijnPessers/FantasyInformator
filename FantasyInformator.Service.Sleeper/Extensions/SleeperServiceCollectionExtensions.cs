using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Service.Sleeper.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Service.Sleeper.Extensions;

/// <summary>
/// Registers what the Sleeper project needs.
/// </summary>
public static class SleeperServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Binds <see cref="SleeperSettings"/> and checks it at startup, so a missing base URL stops the start, not the
        /// first call.
        /// </summary>
        public IServiceCollection AddSleeperOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<SleeperSettings>()
                .Bind(configuration.GetSection(SleeperSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }

        /// <summary>
        /// Registers the Sleeper services and the HTTP client that calls the Sleeper API.
        /// </summary>
        public IServiceCollection AddSleeperServices()
        {
            _ = services.AddHttpClient(
                SleeperHttpClient.Name,
                (serviceProvider, client) =>
                {
                    var settings = serviceProvider.GetRequiredService<IOptions<SleeperSettings>>().Value;
                    client.BaseAddress = settings.BaseUrl;
                });
            _ = services.AddScoped<IFantasyTeamService, FantasyTeamService>();
            _ = services.AddScoped<ILeagueService, LeagueService>();
            _ = services.AddScoped<INflService, NflService>();
            _ = services.AddScoped<IPlayerService, PlayerService>();
            _ = services.AddScoped<IScoringService, ScoringService>();

            return services;
        }
    }
}
