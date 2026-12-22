using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Domain.FantasyTeams;

namespace FantasyInformator.Database.Mappers.FantasyTeams;

internal sealed class OwnerMapper : EntityMapper<Owner, OwnerDb>
{
    protected override Owner Map(OwnerDb source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };

    protected override OwnerDb Map(Owner source, EntityMapContext context) =>
        new()
        {
            ExternalId = source.ExternalId,
            Name = source.Name,
        };
}
