using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Schema.Definitions;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Schema;

/// <summary>
/// The tables of the League group.
/// </summary>
public static class LeagueSchema
{
    /// <summary>
    /// Sets up the League tables in <paramref name="modelBuilder"/>.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<LeagueDb>(league =>
        {
            _ = league.Property(x => x.ExternalId).HasMaxLength(ColumnSizes.ExternalId);
            _ = league.Property(x => x.Name).HasMaxLength(ColumnSizes.Name);
            _ = league.HasIndex(x => x.ExternalId).IsUnique();
        });

        _ = modelBuilder.Entity<LeagueInstanceDb>(leagueInstance =>
        {
            _ = leagueInstance.Property(x => x.ExternalId).HasMaxLength(ColumnSizes.ExternalId);
            _ = leagueInstance.Property(x => x.PreviousExternalId).HasMaxLength(ColumnSizes.ExternalId);
            _ = leagueInstance.HasIndex(x => x.ExternalId).IsUnique();

            _ = leagueInstance.HasOne(li => li.League)
                .WithMany(l => l.LeagueInstances)
                .HasForeignKey(li => li.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = leagueInstance.HasOne(li => li.Season)
                .WithMany(s => s.LeagueInstances)
                .HasForeignKey(li => li.SeasonId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
