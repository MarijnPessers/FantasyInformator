using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Models.Scoring;
using FantasyInformator.Domain.Scoring;

namespace FantasyInformator.Database.Mappers.Scoring;

internal sealed class PlayerSeasonStatsMapper : EntityMapper<PlayerSeasonStats, PlayerSeasonStatsDb>
{
    protected override PlayerSeasonStats Map(PlayerSeasonStatsDb source, EntityMapContext context) =>
        new()
        {
            PlayerId = source.PlayerId,
            LeagueInstanceId = source.LeagueInstanceId,
            TotalScore = source.TotalScore,
            GamesActive = source.GamesActive,
            AverageScore = source.AverageScore,
            AverageScoreLast3 = source.AverageScoreLast3,
            MedianScore = source.MedianScore,
        };

    protected override PlayerSeasonStatsDb Map(PlayerSeasonStats source, EntityMapContext context) =>
        new()
        {
            // find the id for PlayerDb belonging to the external id provided
            PlayerId = context.FindId<PlayerDb>(source.Player?.ExternalId) ?? source.PlayerId,
            // find the id for LeagueInstanceDb belonging to the external id provided
            LeagueInstanceId = context.FindId<LeagueInstanceDb>(source.LeagueInstance?.ExternalId)
                ?? source.LeagueInstanceId,
            TotalScore = source.TotalScore,
            GamesActive = source.GamesActive,
            AverageScore = source.AverageScore,
            AverageScoreLast3 = source.AverageScoreLast3,
            MedianScore = source.MedianScore,
        };
}
