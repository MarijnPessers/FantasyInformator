using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Returns one <see cref="PlayerPosition"/> per different position among <c>position</c> and <c>fantasy_positions</c>
/// of a Sleeper player, with position stubs that hold only the <c>Abbreviation</c>, and throws when a position code is
/// empty.
/// </summary>
internal sealed class PlayerPositionsMapper : SleeperMapper<SleeperModels.Player, List<PlayerPosition>>
{
    protected override List<PlayerPosition> Map(SleeperModels.Player input, MapContext context)
    {
        var positionCodes = input.FantasyPositions.AsEnumerable();

        if (input.Position is not null)
        {
            positionCodes = positionCodes.Prepend(input.Position);
        }

        List<string> distinctPositionCodes = [.. positionCodes.Distinct()];

        foreach (var positionCode in distinctPositionCodes)
        {
            ArgumentException.ThrowIfNullOrEmpty(positionCode);
        }

        return [.. distinctPositionCodes
            .Select(x => new PlayerPosition
            {
                Position = new Position { Abbreviation = x },
            })];
    }
}
