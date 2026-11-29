using System.Globalization;
using FantasyInformator.Domain.Nfl;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps the Sleeper state and schedule to the Nfl group.
/// Links to other records are stubs that hold only the <c>ExternalId</c>.
/// </summary>
internal static class NflMapper
{
    /// <summary>Throws when the season of the state is not a number.</summary>
    public static Season ToSeason(SleeperModels.State state) =>
        new()
        {
            Year = int.Parse(state.Season, CultureInfo.InvariantCulture),
            CurrentWeek = state.Week,
        };

    /// <summary>
    /// The schedule gives only the day, so <c>KickoffUtc</c> is midnight UTC of that day until the time of day
    /// from the nflverse schedule replaces it. The season is not on the schedule game; the caller sets it.
    /// Throws when a team code is empty.
    /// </summary>
    public static Game ToGame(SleeperModels.Game game)
    {
        ArgumentException.ThrowIfNullOrEmpty(game.Home);
        ArgumentException.ThrowIfNullOrEmpty(game.Away);

        return new()
        {
            ExternalId = game.GameId,
            Week = game.Week,
            KickoffUtc = game.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            HomeNflTeam = new NflTeam { ExternalId = game.Home },
            AwayNflTeam = new NflTeam { ExternalId = game.Away },
        };
    }
}
