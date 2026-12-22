using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.FantasyTeams;

namespace FantasyInformator.Database.Mappers.FantasyTeams;

internal sealed class RosteredPlayerMapper : EntityMapper<RosteredPlayer, RosteredPlayerDb>
{
    protected override RosteredPlayer Map(RosteredPlayerDb source, EntityMapContext context) =>
        new()
        {
            FantasyTeamId = source.FantasyTeamId,
            PlayerId = source.PlayerId,
            SlotId = source.SlotId,
        };

    protected override RosteredPlayerDb Map(RosteredPlayer source, EntityMapContext context) =>
        new()
        {
            // find the id for FantasyTeamDb belonging to the league instance and external id provided
            FantasyTeamId = FindFantasyTeamId(source.FantasyTeam, context) ?? source.FantasyTeamId,
            // find the id for PlayerDb belonging to the external id provided
            PlayerId = context.FindId<PlayerDb>(source.Player?.ExternalId) ?? source.PlayerId,
            // find the id for SlotDb belonging to the external id provided
            SlotId = context.FindId<SlotDb>(source.Slot?.ExternalId) ?? source.SlotId,
        };

    /// <summary>
    /// Returns the Id of a fantasy team. Its unique key is a combined key of LeagueInstanceId and ExternalId.
    /// </summary>
    private static Guid? FindFantasyTeamId(FantasyTeam? fantasyTeam, EntityMapContext context)
    {
        var leagueInstanceId = context.FindId<LeagueInstanceDb>(fantasyTeam?.LeagueInstance?.ExternalId)
            ?? fantasyTeam?.LeagueInstanceId;

        return context.FindId<FantasyTeamDb>(leagueInstanceId, fantasyTeam?.ExternalId);
    }
}
