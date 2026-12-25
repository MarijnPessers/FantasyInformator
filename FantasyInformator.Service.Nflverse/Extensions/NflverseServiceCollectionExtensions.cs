using FantasyInformator.Service.Nflverse.Services;
using FantasyInformator.Service.Nflverse.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Service.Nflverse.Extensions;

/// <summary>
/// Registers what this project needs.
/// </summary>
public static class NflverseServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Binds the settings and checks them at startup.
        /// </summary>
        public IServiceCollection AddNflverseOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<NflverseSettings>()
                .Bind(configuration.GetSection(NflverseSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }

        /// <summary>
        /// Registers the HTTP client.
        /// </summary>
        public IServiceCollection AddNflverseServices()
        {
            _ = services.AddHttpClient(
                NflverseHttpClient.Name,
                (serviceProvider, client) =>
                {
                    var settings = serviceProvider.GetRequiredService<IOptions<NflverseSettings>>().Value;
                    client.BaseAddress = settings.BaseUrl;
                });

            return services;
        }
    }
}
