using System.Globalization;
using FantasyInformator.Domain.Nfl;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps the Sleeper state and schedule to a season and games, with links as stubs that hold only the
/// <c>ExternalId</c>.
/// </summary>
internal static class NflMapper
{
    /// <summary>
    /// Copies <paramref name="state"/> into a <see cref="Season"/> with its current week, and throws when its season
    /// isn't a number.
    /// </summary>
    public static Season ToSeason(SleeperModels.State state) =>
        new()
        {
            Year = int.Parse(state.Season, CultureInfo.InvariantCulture),
            CurrentWeek = state.Week,
        };

    /// <summary>
    /// Copies <paramref name="game"/> into a <see cref="Game"/> without its season and with its kickoff at midnight UTC,
    /// because the schedule gives only the day, and throws when a team code is empty.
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
