using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Domain.Lineups;

namespace FantasyInformator.Database.Mappers.Lineups;

internal sealed class LeagueSlotMapper : EntityMapper<LeagueSlot, LeagueSlotDb>
{
    protected override LeagueSlot Map(LeagueSlotDb source, EntityMapContext context) =>
        new()
        {
            LeagueInstanceId = source.LeagueInstanceId,
            SlotId = source.SlotId,
            Count = source.Count,
        };

    protected override LeagueSlotDb Map(LeagueSlot source, EntityMapContext context) =>
        new()
        {
            // find the id for LeagueInstanceDb belonging to the external id provided
            LeagueInstanceId = context.FindId<LeagueInstanceDb>(source.LeagueInstance?.ExternalId)
                ?? source.LeagueInstanceId,
            // find the id for SlotDb belonging to the external id provided
            SlotId = context.FindId<SlotDb>(source.Slot?.ExternalId) ?? source.SlotId,
            Count = source.Count,
        };
}
