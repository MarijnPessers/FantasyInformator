namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The league of <c>GET /league/&lt;league_id&gt;</c> and of the user-leagues call, with only the fields the
/// application uses.
/// </summary>
internal class League
{
    public string LeagueId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The season as Sleeper writes it, such as "2025".
    /// </summary>
    public string Season { get; set; } = string.Empty;

    public string? PreviousLeagueId { get; set; }

    /// <summary>
    /// The slots of the lineup, one entry per slot, such as "QB", "FLEX" or "BN".
    /// </summary>
    public List<string> RosterPositions { get; init; } = [];

    public LeagueSettings Settings { get; set; } = new();
}
