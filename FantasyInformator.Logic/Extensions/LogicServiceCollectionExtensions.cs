using FantasyInformator.Database.Extensions;
using FantasyInformator.Logic.Services.Databases;
using FantasyInformator.Logic.Services.FantasyTeams;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.Logic.Extensions;

/// <summary>
/// Registers what the Logic project needs.
/// </summary>
public static class LogicServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Logic services and what the projects it uses need.
        /// </summary>
        public IServiceCollection AddLogicServices(IConfiguration configuration)
        {
            _ = services.AddDatabaseOptions(configuration);
            _ = services.AddSharedOptions(configuration);
            _ = services.AddDatabaseServices();
            _ = services.AddSleeperServices();
            _ = services.AddScoped<IDatabaseWakeUpLogic, DatabaseWakeUpLogic>();
            _ = services.AddScoped<IOwnerLogic, OwnerLogic>();
            _ = services.AddScoped<IPlayerLogic, PlayerLogic>();

            return services;
        }
    }
}
