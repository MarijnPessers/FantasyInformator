using System.Globalization;
using System.Text.Json;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Services;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// Makes the answer texts of the web API.
/// </summary>
public static class SleeperAnswers
{
    /// <summary>
    /// Returns the answer text with these players.
    /// </summary>
    public static string CreatePlayersText(IEnumerable<Player> players) =>
        JsonSerializer.Serialize(
            players.ToDictionary(player => player.ExternalId, CreateExternalPlayer),
            SleeperJson.SerializerOptions);

    /// <summary>
    /// Returns the answer text with this season and its current week.
    /// </summary>
    public static string CreateSeasonText(Season season) =>
        JsonSerializer.Serialize(
            new { Season = season.Year.ToString(CultureInfo.InvariantCulture), Week = season.CurrentWeek },
            SleeperJson.SerializerOptions);

    /// <summary>
    /// Returns an object with the fields of a player in the answer.
    /// </summary>
    private static object CreateExternalPlayer(Player player) =>
        new { FirstName = player.Name, LastName = string.Empty, Team = player.CurrentNflTeam?.ExternalId };
}
