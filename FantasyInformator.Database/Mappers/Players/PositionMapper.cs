using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Mappers.Players;

internal sealed class PositionMapper : EntityMapper<Position, PositionDb>
{
    protected override Position Map(PositionDb source, EntityMapContext context) =>
        new()
        {
            Name = source.Name,
            Abbreviation = source.Abbreviation,
            IsDominant = source.IsDominant,
        };

    protected override PositionDb Map(Position source, EntityMapContext context) =>
        new()
        {
            Name = source.Name,
            Abbreviation = source.Abbreviation,
            IsDominant = source.IsDominant,
        };
}
