namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// One game of the unofficial schedule call, as seen in a live answer, with only the fields the application uses.
/// </summary>
internal class Game
{
    public string GameId { get; set; } = string.Empty;

    public int Week { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>
    /// The abbreviation of the home team, such as "KC".
    /// </summary>
    public string Home { get; set; } = string.Empty;

    /// <summary>
    /// The abbreviation of the away team.
    /// </summary>
    public string Away { get; set; } = string.Empty;
}
