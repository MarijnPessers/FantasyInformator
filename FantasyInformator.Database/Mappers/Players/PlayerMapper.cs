using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Mappers.Players;

internal sealed class PlayerMapper : EntityMapper<Player, PlayerDb>
{
    protected override Player Map(PlayerDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
            CurrentNflTeamId = source.CurrentNflTeamId,
            InjuryStatus = source.InjuryStatus,
        };

    protected override PlayerDb Map(Player source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
            // find the id for NflTeamDb belonging to the external id provided
            CurrentNflTeamId = context.FindId<NflTeamDb>(source.CurrentNflTeam?.ExternalId) ?? source.CurrentNflTeamId,
            InjuryStatus = source.InjuryStatus,
        };
}
