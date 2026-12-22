using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Database.Mappers.Nfl;

internal sealed class NflTeamMapper : EntityMapper<NflTeam, NflTeamDb>
{
    protected override NflTeam Map(NflTeamDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };

    protected override NflTeamDb Map(NflTeam source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };
}
