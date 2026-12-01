using FantasyInformator.Domain.Nfl;
using NflverseModels = FantasyInformator.Service.Nflverse.Services.Models;

namespace FantasyInformator.Service.Nflverse.Mappers;

/// <summary>
/// Maps a line of the nflverse <c>games.csv</c> to a <see cref="Game"/>.
/// </summary>
internal static class NflScheduleMapper
{
    private const string EasternTimeZoneId = "America/New_York";

    private static readonly TimeZoneInfo EasternTimeZone = TimeZoneInfo.FindSystemTimeZoneById(EasternTimeZoneId);

    /// <summary>
    /// Copies <paramref name="game"/> into a <see cref="Game"/> with its kickoff in UTC and stub teams that hold only
    /// the Sleeper team code, and throws when the kickoff doesn't exist in Eastern time or a team code is empty.
    /// </summary>
    public static Game ToGame(NflverseModels.Game game)
    {
        ArgumentException.ThrowIfNullOrEmpty(game.HomeTeam);
        ArgumentException.ThrowIfNullOrEmpty(game.AwayTeam);

        return new()
        {
            Week = game.Week,
            KickoffUtc = TimeZoneInfo.ConvertTimeToUtc(game.Gameday.ToDateTime(game.Gametime), EasternTimeZone),
            HomeNflTeam = new NflTeam { ExternalId = TeamCodes.ToSleeperCode(game.HomeTeam) },
            AwayNflTeam = new NflTeam { ExternalId = TeamCodes.ToSleeperCode(game.AwayTeam) },
        };
    }
}
