namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// One player of <c>GET /players/nfl</c>, an object keyed by player id, with only the fields the application uses.
/// </summary>
internal class Player
{
    public string PlayerId { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// The main position, such as "QB".
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// Every position the player can fill in a fantasy lineup.
    /// </summary>
    public List<string> FantasyPositions { get; init; } = [];

    /// <summary>
    /// The NFL team abbreviation, such as "KC".
    /// </summary>
    public string? Team { get; set; }

    public string? InjuryStatus { get; set; }
}
