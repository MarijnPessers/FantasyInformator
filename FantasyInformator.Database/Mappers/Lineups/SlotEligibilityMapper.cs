using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Lineups;

namespace FantasyInformator.Database.Mappers.Lineups;

internal sealed class SlotEligibilityMapper : EntityMapper<SlotEligibility, SlotEligibilityDb>
{
    protected override SlotEligibility Map(SlotEligibilityDb source, EntityMapContext context) =>
        new()
        {
            PositionId = source.PositionId,
            SlotId = source.SlotId,
            IsPreferred = source.IsPreferred,
        };

    protected override SlotEligibilityDb Map(SlotEligibility source, EntityMapContext context) =>
        new()
        {
            // find the id for PositionDb belonging to the abbreviation provided
            PositionId = context.FindId<PositionDb>(source.Position?.Abbreviation) ?? source.PositionId,
            // find the id for SlotDb belonging to the external id provided
            SlotId = context.FindId<SlotDb>(source.Slot?.ExternalId) ?? source.SlotId,
            IsPreferred = source.IsPreferred,
        };
}
