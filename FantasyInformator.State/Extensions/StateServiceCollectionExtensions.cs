using System.Reflection;
using FantasyInformator.Logic.Extensions;
using FantasyInformator.Shared.Notices;
using FantasyInformator.State.Notices;
using FantasyInformator.State.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.State;

namespace FantasyInformator.State.Extensions;

public static class StateServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the services of State and Logic, and checks <see cref="StateSettings"/> when the application starts.
        /// </summary>
        public IServiceCollection AddStateServices(IConfiguration configuration)
        {
            _ = services.AddGeneratedMediator<ClientPipeline>();
            _ = services.AddTimeWarpState(x =>
            {
                x.Assemblies = [Assembly.GetExecutingAssembly()];
                _ = x.UseReduxDevTools();
            });
            _ = services.AddScoped<INoticeBoard, NoticeBoard>();

            _ = services.AddOptions<StateSettings>()
                .Bind(configuration.GetSection(StateSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services.AddLogicServices(configuration);
        }
    }
}
