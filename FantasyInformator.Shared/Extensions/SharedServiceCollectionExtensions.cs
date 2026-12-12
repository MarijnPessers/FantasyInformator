using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.Files;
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
        /// not the first update. Also registers <see cref="LimitedCallerNames"/> and <see cref="ITextFileWriter"/> once for
        /// the whole application.
        /// </summary>
        public IServiceCollection AddSharedOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<SharedSettings>()
                .Bind(configuration.GetSection(SharedSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            _ = services.AddSingleton<LimitedCallerNames>();
            _ = services.AddSingleton<ITextFileWriter, TextFileWriter>();

            return services;
        }
    }
}
