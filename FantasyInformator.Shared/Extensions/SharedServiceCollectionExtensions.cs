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
        /// Registers the services and settings of this project, and checks the settings at startup.
        /// </summary>
        public IServiceCollection AddSharedOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<SharedSettings>()
                .Bind(configuration.GetSection(SharedSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            _ = services.AddSingleton<LimitedCallerNames>();
            _ = services.AddSingleton<IApiCallerNames, ApiCallerNames>();
            _ = services.AddSingleton<ITextFileReader, TextFileReader>();
            _ = services.AddSingleton<ITextFileWriter, TextFileWriter>();
            _ = services.AddSingleton<ILimitedCallDataFile, LimitedCallDataFile>();
            _ = services.AddScoped<IUnsavedLimitedCallDataChecker, UnsavedLimitedCallDataChecker>();

            return services;
        }
    }
}
