using System.Globalization;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies the Sleeper state into a <see cref="Season"/> with its current week, and throws when its season isn't a
/// number.
/// </summary>
internal sealed class SeasonMapper : SleeperMapper<SleeperModels.State, Season>
{
    protected override Season Map(SleeperModels.State input, MapContext context) =>
        new()
        {
            Year = int.Parse(input.Season, CultureInfo.InvariantCulture),
            CurrentWeek = input.Week,
        };
}
