namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The points of the players of one fantasy team in one week.
/// </summary>
internal class Matchup
{
    /// <summary>
    /// The points of each player id, scored with the league's scoring, or null when the player didn't play.
    /// </summary>
    public Dictionary<string, double?> PlayersPoints { get; init; } = [];
}
