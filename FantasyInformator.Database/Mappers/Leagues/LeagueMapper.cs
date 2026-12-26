using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Database.Mappers.Leagues;

internal sealed class LeagueMapper : EntityMapper<League, LeagueDb>
{
    protected override League Map(LeagueDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };

    protected override LeagueDb Map(League source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };
}
