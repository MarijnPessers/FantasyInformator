using FantasyInformator.Database.Models.Administration;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Models.Scoring;
using FantasyInformator.Database.Schema;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Context;

/// <summary>
/// The tables of the database.
/// </summary>
public class FantasyInformatorDbContext(DbContextOptions<FantasyInformatorDbContext> options) : DbContext(options)
{
    internal DbSet<LeagueDb> Leagues =>
        Set<LeagueDb>();

    internal DbSet<LeagueInstanceDb> LeagueInstances =>
        Set<LeagueInstanceDb>();

    internal DbSet<OwnerDb> Owners =>
        Set<OwnerDb>();

    internal DbSet<FantasyTeamDb> FantasyTeams =>
        Set<FantasyTeamDb>();

    internal DbSet<RosteredPlayerDb> RosteredPlayers =>
        Set<RosteredPlayerDb>();

    internal DbSet<PlayerDb> Players =>
        Set<PlayerDb>();

    internal DbSet<PositionDb> Positions =>
        Set<PositionDb>();

    internal DbSet<PlayerPositionDb> PlayerPositions =>
        Set<PlayerPositionDb>();

    internal DbSet<GameAppearanceDb> GameAppearances =>
        Set<GameAppearanceDb>();

    internal DbSet<SeasonDb> Seasons =>
        Set<SeasonDb>();

    internal DbSet<NflTeamDb> NflTeams =>
        Set<NflTeamDb>();

    internal DbSet<GameDb> Games =>
        Set<GameDb>();

    internal DbSet<SlotDb> Slots =>
        Set<SlotDb>();

    internal DbSet<LeagueSlotDb> LeagueSlots =>
        Set<LeagueSlotDb>();

    internal DbSet<SlotEligibilityDb> SlotEligibilities =>
        Set<SlotEligibilityDb>();

    internal DbSet<FantasyScoreDb> FantasyScores =>
        Set<FantasyScoreDb>();

    internal DbSet<PlayerSeasonStatsDb> PlayerSeasonStats =>
        Set<PlayerSeasonStatsDb>();

    internal DbSet<LastSleeperCallDb> LastSleeperCalls =>
        Set<LastSleeperCallDb>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        LeagueSchema.Configure(modelBuilder);
        FantasyTeamSchema.Configure(modelBuilder);
        PlayerSchema.Configure(modelBuilder);
        NflSchema.Configure(modelBuilder);
        LineupSchema.Configure(modelBuilder);
        ScoringSchema.Configure(modelBuilder);
        AdministrationSchema.Configure(modelBuilder);
    }
}
