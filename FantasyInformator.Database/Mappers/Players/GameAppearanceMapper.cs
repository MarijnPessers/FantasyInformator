using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Mappers.Players;

internal sealed class GameAppearanceMapper : EntityMapper<GameAppearance, GameAppearanceDb>
{
    protected override GameAppearance Map(GameAppearanceDb source, EntityMapContext context) =>
        new()
        {
            PlayerId = source.PlayerId,
            GameId = source.GameId,
            IsHome = source.IsHome,
        };

    protected override GameAppearanceDb Map(GameAppearance source, EntityMapContext context) =>
        new()
        {
            // find the id for PlayerDb belonging to the external id provided
            PlayerId = context.FindId<PlayerDb>(source.Player?.ExternalId) ?? source.PlayerId,
            // find the id for GameDb belonging to the external id provided
            GameId = context.FindId<GameDb>(source.Game?.ExternalId) ?? source.GameId,
            IsHome = source.IsHome,
        };
}
