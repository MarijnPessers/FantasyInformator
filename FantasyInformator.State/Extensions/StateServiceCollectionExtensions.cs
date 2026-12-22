using System.Reflection;
using FantasyInformator.Logic.Extensions;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Behaviors;
using FantasyInformator.State.LimitedCalls;
using FantasyInformator.State.Notices;
using FantasyInformator.State.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator.Generated;
using TimeWarp.State;

namespace FantasyInformator.State.Extensions;

/// <summary>
/// Registers what the State project needs.
/// </summary>
public static class StateServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the services of State and Logic.
        /// </summary>
        public IServiceCollection AddStateServices(IConfiguration configuration)
        {
            _ = services.AddGeneratedMediator<ClientPipeline>();
            _ = services.AddTimeWarpState(x =>
            {
                x.Assemblies = [Assembly.GetExecutingAssembly()];
                // Turns off the copy of the state before each action, since changes inside a player would stay anyway.
                x.UseStateTransactionBehavior = false;
            });
            _ = services.AddTimeWarpStateBlazor();
            _ = services.AddScoped<StateLocks>();
            _ = services.AddScoped<INoticeBoard, NoticeBoard>();
            _ = services.AddScoped<ILimitedCallRegister, LimitedCallRegister>();
            _ = services.AddOptions<StateLoggingSettings>()
                .Bind(configuration.GetSection(StateLoggingSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services.AddLogicServices(configuration);
        }
    }
}
