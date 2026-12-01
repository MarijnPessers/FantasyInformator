namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The stat line of one player in one game, from the unofficial weekly stats call, as seen in a live answer, with only
/// the fields the application uses.
/// </summary>
internal class StatLine
{
    public string PlayerId { get; set; } = string.Empty;

    public string GameId { get; set; } = string.Empty;

    /// <summary>
    /// The team the player played for in this game.
    /// </summary>
    public string Team { get; set; } = string.Empty;
}
