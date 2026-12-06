using System.Reflection;
using FantasyInformator.Database.Extensions;
using FantasyInformator.Logic.LimitedCalls;
using FantasyInformator.Logic.Services.Databases;
using FantasyInformator.Logic.Services.FantasyTeams;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.SessionRecords.Notices;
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
            // Wraps each Sleeper service in a LimitedCallProxy, so it only works after AddSleeperServices has
            // registered them.
            WrapInLimitedCallProxies(services, typeof(SleeperServiceCollectionExtensions).Assembly);
            _ = services.AddScoped<IDatabaseWakeUpLogic, DatabaseWakeUpLogic>();
            _ = services.AddScoped<IOwnerLogic, OwnerLogic>();
            _ = services.AddScoped<IPlayerLogic, PlayerLogic>();

            return services;
        }
    }

    /// <summary>
    /// Replaces each registered service whose interface is in <paramref name="assembly"/> with a
    /// <see cref="LimitedCallProxy"/> around it, so every call to it handles limited calls.
    /// </summary>
    private static void WrapInLimitedCallProxies(IServiceCollection services, Assembly assembly)
    {
        for (var index = 0; index < services.Count; index++)
        {
            var descriptor = services[index];

            if (descriptor.IsKeyedService
                || !descriptor.ServiceType.IsInterface
                || descriptor.ServiceType.Assembly != assembly)
            {
                continue;
            }

            services[index] = ServiceDescriptor.Describe(
                descriptor.ServiceType,
                serviceProvider => LimitedCallProxy.Create(
                    descriptor.ServiceType,
                    CreateService(serviceProvider, descriptor),
                    serviceProvider.GetRequiredService<IDatabaseLastApiCallService>(),
                    serviceProvider.GetRequiredService<INoticeBoard>()),
                descriptor.Lifetime);
        }
    }

    /// <summary>
    /// Makes the service that <paramref name="descriptor"/> registers, the way the container would.
    /// </summary>
    private static object CreateService(IServiceProvider serviceProvider, ServiceDescriptor descriptor) =>
        descriptor.ImplementationInstance
        ?? descriptor.ImplementationFactory?.Invoke(serviceProvider)
        ?? ActivatorUtilities.CreateInstance(serviceProvider, descriptor.ImplementationType!);
}
