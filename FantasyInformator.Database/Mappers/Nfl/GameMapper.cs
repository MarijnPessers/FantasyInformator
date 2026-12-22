using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Database.Mappers.Nfl;

internal sealed class GameMapper : EntityMapper<Game, GameDb>
{
    protected override Game Map(GameDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            SeasonId = source.SeasonId,
            Week = source.Week,
            HomeNflTeamId = source.HomeNflTeamId,
            AwayNflTeamId = source.AwayNflTeamId,
            KickoffUtc = source.KickoffUtc,
        };

    protected override GameDb Map(Game source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            // find the id for SeasonDb belonging to the year provided
            SeasonId = context.FindId<SeasonDb>(source.Season?.Year) ?? source.SeasonId,
            Week = source.Week,
            // find the id for NflTeamDb belonging to the external id provided
            HomeNflTeamId = context.FindId<NflTeamDb>(source.HomeNflTeam?.ExternalId) ?? source.HomeNflTeamId,
            // find the id for NflTeamDb belonging to the external id provided
            AwayNflTeamId = context.FindId<NflTeamDb>(source.AwayNflTeam?.ExternalId) ?? source.AwayNflTeamId,
            KickoffUtc = source.KickoffUtc,
        };
}
