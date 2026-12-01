namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The state of <c>GET /state/nfl</c>, with only the fields the application uses.
/// </summary>
internal class State
{
    /// <summary>
    /// The current NFL season as Sleeper writes it, such as "2025".
    /// </summary>
    public string Season { get; set; } = string.Empty;

    public int Week { get; set; }
}
