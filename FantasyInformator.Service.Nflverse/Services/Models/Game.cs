namespace FantasyInformator.Service.Nflverse.Services.Models;

/// <summary>
/// One line of the nflverse <c>games.csv</c>, with only the columns the application uses.
/// </summary>
internal class Game
{
    public int Season { get; set; }

    /// <summary>
    /// "REG" for a regular season game; other values are preseason and postseason games.
    /// </summary>
    public string GameType { get; set; } = string.Empty;

    public int Week { get; set; }

    public DateOnly Gameday { get; set; }

    /// <summary>
    /// The kickoff time in Eastern time, 24-hour, whatever the time zone of the stadium.
    /// </summary>
    public TimeOnly Gametime { get; set; }

    public string AwayTeam { get; set; } = string.Empty;

    public string HomeTeam { get; set; } = string.Empty;
}
