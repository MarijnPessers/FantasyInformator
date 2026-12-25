using System.Reflection;
using FantasyInformator.Database.Extensions;
using FantasyInformator.Logic.LimitedCalls;
using FantasyInformator.Logic.Locks;
using FantasyInformator.Logic.Services.FantasyTeams;
using FantasyInformator.Logic.Services.Nfl;
using FantasyInformator.Logic.Services.Players;
using FantasyInformator.Logic.Services.Startup;
using FantasyInformator.Service.Nflverse.Extensions;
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
            _ = services.AddSharedOptions(configuration);
            _ = services.AddDatabaseOptions(configuration).AddDatabaseServices();
            _ = services.AddNflverseOptions(configuration).AddNflverseServices();
            _ = services.AddSleeperOptions(configuration).AddSleeperServices();
            _ = services.AddScoped<IStartupLogic, StartupLogic>();
            _ = services.AddScoped<IOwnerLogic, OwnerLogic>();
            _ = services.AddScoped<IPlayerLogic, PlayerLogic>();
            _ = services.AddScoped<ISeasonLogic, SeasonLogic>();
            // Only wraps the services that are registered above this line.
            WrapInLimitedCallProxies(services, typeof(SleeperServiceCollectionExtensions).Assembly);
            WrapInLimitedCallProxies(services, typeof(NflverseServiceCollectionExtensions).Assembly);
            WrapInMethodLockProxies(services);

            return services;
        }
    }

    /// <summary>
    /// Puts a limited call proxy around each registered service whose interface is in the given project.
    /// </summary>
    private static void WrapInLimitedCallProxies(IServiceCollection services, Assembly assembly) =>
        WrapInProxies(
            services,
            assembly,
            (serviceProvider, innerServiceType, innerService) => LimitedCallProxy.Create(
                innerServiceType,
                innerService,
                serviceProvider.GetRequiredService<IDatabaseLastApiCallService>()));

    /// <summary>
    /// Puts a method lock proxy around each registered Logic class.
    /// </summary>
    private static void WrapInMethodLockProxies(IServiceCollection services) =>
        WrapInProxies(
            services,
            typeof(LogicServiceCollectionExtensions).Assembly,
            (_, logicServiceType, logicService) => MethodLockProxy.CreateProxy(logicServiceType, logicService));

    /// <summary>
    /// Puts a proxy around each registered service whose interface is in the given project.
    /// </summary>
    private static void WrapInProxies(
        IServiceCollection services,
        Assembly assembly,
        Func<IServiceProvider, Type, object, object> createProxy)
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
                serviceProvider => createProxy(
                    serviceProvider,
                    descriptor.ServiceType,
                    CreateService(serviceProvider, descriptor)),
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
