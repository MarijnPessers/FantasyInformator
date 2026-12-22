using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Mappers.Players;

internal sealed class PlayerPositionMapper : EntityMapper<PlayerPosition, PlayerPositionDb>
{
    protected override PlayerPosition Map(PlayerPositionDb source, EntityMapContext context) =>
        new()
        {
            PlayerId = source.PlayerId,
            PositionId = source.PositionId,
        };

    protected override PlayerPositionDb Map(PlayerPosition source, EntityMapContext context) =>
        new()
        {
            // find the id for PlayerDb belonging to the external id provided
            PlayerId = context.FindId<PlayerDb>(source.Player?.ExternalId) ?? source.PlayerId,
            // find the id for PositionDb belonging to the abbreviation provided
            PositionId = context.FindId<PositionDb>(source.Position?.Abbreviation) ?? source.PositionId,
        };
}
