using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Database.Mappers.Leagues;

internal sealed class LeagueInstanceMapper : EntityMapper<LeagueInstance, LeagueInstanceDb>
{
    protected override LeagueInstance Map(LeagueInstanceDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            PreviousExternalId = source.PreviousExternalId,
            LeagueId = source.LeagueId,
            SeasonId = source.SeasonId,
        };

    protected override LeagueInstanceDb Map(LeagueInstance source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            PreviousExternalId = source.PreviousExternalId,
            // find the id for LeagueDb belonging to the external id provided
            LeagueId = context.FindId<LeagueDb>(source.League?.ExternalId) ?? source.LeagueId,
            // find the id for SeasonDb belonging to the year provided
            SeasonId = context.FindId<SeasonDb>(source.Season?.Year) ?? source.SeasonId,
        };
}
