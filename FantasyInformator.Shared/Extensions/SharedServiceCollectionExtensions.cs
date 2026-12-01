using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.Shared.Extensions;

/// <summary>
/// Registers what the Shared project needs.
/// </summary>
public static class SharedServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Binds <see cref="SharedSettings"/> and checks it at startup, so a missing Sleeper username stops the start,
        /// not the first update.
        /// </summary>
        public IServiceCollection AddSharedOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<SharedSettings>()
                .Bind(configuration.GetSection(SharedSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }
    }
}
