using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Domain.FantasyTeams;

namespace FantasyInformator.Database.Mappers.FantasyTeams;

internal sealed class FantasyTeamMapper : EntityMapper<FantasyTeam, FantasyTeamDb>
{
    protected override FantasyTeam Map(FantasyTeamDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            OwnerId = source.OwnerId,
            LeagueInstanceId = source.LeagueInstanceId,
            Name = source.Name,
        };

    protected override FantasyTeamDb Map(FantasyTeam source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            // find the id for OwnerDb belonging to the external id provided
            OwnerId = context.FindId<OwnerDb>(source.Owner?.ExternalId) ?? source.OwnerId,
            // find the id for LeagueInstanceDb belonging to the external id provided
            LeagueInstanceId = context.FindId<LeagueInstanceDb>(source.LeagueInstance?.ExternalId)
                ?? source.LeagueInstanceId,
            Name = source.Name,
        };
}
