using FantasyInformator.Service.Sleeper.Services;
using FantasyInformator.Service.Sleeper.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.Service.Sleeper.Extensions;

/// <summary>
/// Registers what the Sleeper project needs.
/// </summary>
public static class SleeperServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Sleeper services.
        /// </summary>
        public IServiceCollection AddSleeperServices()
        {
            _ = services.AddScoped<IPlayerService, PlayerService>();

            return services;
        }
    }
}
