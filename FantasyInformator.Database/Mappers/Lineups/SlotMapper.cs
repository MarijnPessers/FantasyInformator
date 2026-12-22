using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Lineups;
using FantasyInformator.Domain.Lineups;

namespace FantasyInformator.Database.Mappers.Lineups;

internal sealed class SlotMapper : EntityMapper<Slot, SlotDb>
{
    protected override Slot Map(SlotDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
            Abbreviation = source.Abbreviation,
        };

    protected override SlotDb Map(Slot source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
            Abbreviation = source.Abbreviation,
        };
}
