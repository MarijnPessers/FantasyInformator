using FantasyInformator.Domain.Nfl;
using NflverseModels = FantasyInformator.Service.Nflverse.Services.Models;

namespace FantasyInformator.Service.Nflverse.Mappers;

/// <summary>
/// Maps a nflverse schedule row to a <c>Game</c> of the Nfl group.
/// </summary>
internal static class NflScheduleMapper
{
    private const string EasternTimeZoneId = "America/New_York";

    private static readonly TimeZoneInfo EasternTimeZone = TimeZoneInfo.FindSystemTimeZoneById(EasternTimeZoneId);

    /// <summary>
    /// The kickoff in the file is Eastern time, so it is converted to UTC. The teams are stubs that hold only the
    /// <c>ExternalId</c>, written as Sleeper writes the code. The caller matches the game to the Sleeper game by
    /// week and teams. Throws when the time does not exist in Eastern time
    /// (the hour skipped when the clocks go forward), or when a team code is empty.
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
