using FantasyInformator.Database.Context;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Database.Services.FantasyTeams;
using FantasyInformator.Database.Services.Leagues;
using FantasyInformator.Database.Services.Nfl;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Database.Settings;
using FantasyInformator.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Database.Extensions;

/// <summary>
/// Registers what the Database project needs.
/// </summary>
public static class DatabaseServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Binds <see cref="DatabaseSettings"/> and checks it at startup, so a missing connection string stops the start,
        /// not the first save.
        /// </summary>
        public IServiceCollection AddDatabaseOptions(IConfiguration configuration)
        {
            _ = services.AddOptions<DatabaseSettings>()
                .Bind(configuration.GetSection(DatabaseSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }

        /// <summary>
        /// Registers a context factory and the database services, with a factory because a Blazor Server circuit lives
        /// long and a context must not.
        /// </summary>
        public IServiceCollection AddDatabaseServices()
        {
            _ = services.AddDbContextFactory<FantasyInformatorDbContext>((serviceProvider, builder) =>
                builder.UseSqlServer(
                    serviceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value.ConnectionStringApp));
            _ = services.AddScoped<IDatabaseWriteService, DatabaseWriteService>();
            _ = services.AddScoped<IDatabaseReadService, DatabaseReadService>();
            _ = services.AddScoped<IDatabaseModelComparer, DatabaseModelComparer>();
            _ = services.AddScoped<IDatabaseWakeUpService, DatabaseWakeUpService>();
            _ = services.AddScoped<ILastApiCallService, LastApiCallService>();
            _ = services.AddScoped<IImportedDataWriteService, ImportedDataWriteService>();
            _ = services.AddScoped<IImportedDataService, ImportedDataService>();
            _ = services.AddScoped<IFantasyTeamService, FantasyTeamService>();
            _ = services.AddScoped<ILeagueInstanceService, LeagueInstanceService>();
            _ = services.AddScoped<ILeagueService, LeagueService>();
            _ = services.AddScoped<IOwnerService, OwnerService>();
            _ = services.AddScoped<IPlayerService, PlayerService>();
            _ = services.AddScoped<ISeasonService, SeasonService>();

            return services;
        }
    }
}
