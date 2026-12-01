namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// One team's side of a matchup in <c>GET /league/&lt;league_id&gt;/matchups/&lt;week&gt;</c>, with only
/// <c>players_points</c>, which is known from third-party code and not yet seen in a live answer.
/// </summary>
internal class Matchup
{
    /// <summary>
    /// The points of each player id, scored with the league's scoring, or null when the player didn't play.
    /// </summary>
    public Dictionary<string, double?> PlayersPoints { get; init; } = [];
}
