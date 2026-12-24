using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Database.Mappers.Nfl;

internal sealed class SeasonMapper : EntityMapper<Season, SeasonDb>
{
    protected override Season Map(SeasonDb source, EntityMapContext context) =>
        new()
        {
            Year = source.Year,
            CurrentWeek = source.CurrentWeek,
        };

    protected override SeasonDb Map(Season source, EntityMapContext context) =>
        new()
        {
            Year = source.Year,
            CurrentWeek = source.CurrentWeek,
        };
}
