using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper game into a <see cref="Game"/> without its season, with its kickoff at midnight UTC, because the
/// schedule gives only the day, and with team stubs that hold only the <c>ExternalId</c>; throws when a team code is
/// empty.
/// </summary>
internal sealed class GameMapper : SleeperMapper<SleeperModels.Game, Game>
{
    protected override Game Map(SleeperModels.Game input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.Home);
        ArgumentException.ThrowIfNullOrEmpty(input.Away);

        return new()
        {
            ExternalId = input.GameId,
            Week = input.Week,
            KickoffUtc = input.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            HomeNflTeam = new NflTeam { ExternalId = input.Home },
            AwayNflTeam = new NflTeam { ExternalId = input.Away },
        };
    }
}
