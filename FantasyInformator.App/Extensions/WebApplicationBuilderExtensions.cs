using FantasyInformator.App.Circuits;
using FantasyInformator.App.Settings;
using FantasyInformator.State.Extensions;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Serilog;

namespace FantasyInformator.App.Extensions;

/// <summary>
/// Registers what the App needs.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    extension(WebApplicationBuilder builder)
    {
        /// <summary>
        /// Registers Serilog as the logger, with its levels and outputs from the <c>Serilog</c> section.
        /// </summary>
        public void AddSerilog() =>
            _ = builder.Services.AddSerilog((_, loggerConfiguration) => loggerConfiguration
                .ReadFrom.Configuration(builder.Configuration));

        /// <summary>
        /// Registers the Razor components with interactive server rendering, and <see cref="CircuitIdHandler"/> once per
        /// circuit.
        /// </summary>
        public void AddBlazor()
        {
            _ = builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Registers the handler twice under one instance, so Blazor calls it and FrontEndError reads its circuit ID.
            _ = builder.Services.AddScoped<CircuitIdHandler>();
            _ = builder.Services.AddScoped<CircuitHandler>(services => services.GetRequiredService<CircuitIdHandler>());
        }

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
