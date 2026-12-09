namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// One player of the answer of <c>GET /players/nfl</c>, with only the fields the application uses, and without its
/// player id, which is the key of the player in the answer.
/// </summary>
internal class Player
{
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
