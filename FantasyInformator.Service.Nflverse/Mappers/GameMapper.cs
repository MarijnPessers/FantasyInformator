using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Nflverse.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using NflverseModels = FantasyInformator.Service.Nflverse.Services.Models;

namespace FantasyInformator.Service.Nflverse.Mappers;

/// <summary>
/// Copies a line of the nflverse <c>games.csv</c> into a <see cref="Game"/> with its kickoff in UTC and stub teams that
/// hold only the Sleeper team code, and throws when the kickoff doesn't exist in Eastern time or a team code is empty.
/// </summary>
internal sealed class GameMapper : NflverseMapper<NflverseModels.Game, Game>
{
    private const string EasternTimeZoneId = "America/New_York";

    private static readonly TimeZoneInfo EasternTimeZone = TimeZoneInfo.FindSystemTimeZoneById(EasternTimeZoneId);

    protected override Game Map(NflverseModels.Game input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.HomeTeam);
        ArgumentException.ThrowIfNullOrEmpty(input.AwayTeam);

        return new()
        {
            Week = input.Week,
            KickoffUtc = TimeZoneInfo.ConvertTimeToUtc(input.Gameday.ToDateTime(input.Gametime), EasternTimeZone),
            HomeNflTeam = new NflTeam { ExternalId = TeamCodes.ToSleeperCode(input.HomeTeam) },
            AwayNflTeam = new NflTeam { ExternalId = TeamCodes.ToSleeperCode(input.AwayTeam) },
        };
    }
}
