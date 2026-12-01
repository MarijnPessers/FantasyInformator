namespace FantasyInformator.App.Extensions;

/// <summary>
/// Sets up the HTTP pipeline and the endpoints of the App.
/// </summary>
public static class WebApplicationExtensions
{
    extension(WebApplication app)
    {
        /// <summary>
        /// Sets up the HTTP pipeline, with the error page and HSTS outside development.
        /// </summary>
        public void UseHttpPipeline()
        {
            if (!app.Environment.IsDevelopment())
            {
                _ = app.UseExceptionHandler("/Error", true);

                // HSTS lasts 30 days by default, see https://aka.ms/aspnetcore-hsts.
                _ = app.UseHsts();
            }

            _ = app.UseStatusCodePagesWithReExecute("/not-found", null, true);
            _ = app.UseHttpsRedirection();
            _ = app.UseAntiforgery();
        }

        /// <summary>
        /// Maps the static assets and the Razor components with interactive server rendering.
        /// </summary>
        public void MapBlazor()
        {
            _ = app.MapStaticAssets();
            _ = app.MapRazorComponents<Components.App>()
                .AddInteractiveServerRenderMode();
        }
    }
}
