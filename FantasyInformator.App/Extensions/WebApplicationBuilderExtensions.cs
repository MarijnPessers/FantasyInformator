using FantasyInformator.App.Settings;
using FantasyInformator.State.Extensions;

namespace FantasyInformator.App.Extensions;

/// <summary>
/// Registers what the App needs.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    extension(WebApplicationBuilder builder)
    {
        /// <summary>
        /// Registers the Razor components with interactive server rendering.
        /// </summary>
        public void AddBlazor() =>
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

        /// <summary>
        /// Binds <see cref="AppSettings"/> from the <see cref="AppSettings.SectionName"/> section.
        /// </summary>
        public void AddAppOptions() =>
            _ = builder.Services.AddOptions<AppSettings>()
                .Bind(builder.Configuration.GetSection(AppSettings.SectionName));

        /// <summary>
        /// Registers the services of State and the projects it uses.
        /// </summary>
        public void AddStateServices() =>
            builder.Services.AddStateServices(builder.Configuration);
    }
}
