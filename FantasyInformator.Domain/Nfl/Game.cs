using FantasyInformator.Domain.Players;

namespace FantasyInformator.Domain.Nfl;

/// <summary>
/// An NFL game in one week of a season, with its home and away team and the players who played in it.
/// </summary>
public class Game : BaseEntity
{
    public string ExternalId { get; set; } = string.Empty;

    public Guid SeasonId { get; set; }

    public Season? Season { get; set; }

    public int Week { get; set; }

    public Guid HomeNflTeamId { get; set; }

    public NflTeam? HomeNflTeam { get; set; }

    public Guid AwayNflTeamId { get; set; }

    public NflTeam? AwayNflTeam { get; set; }

    public DateTime KickoffUtc { get; set; }

    public List<GameAppearance>? GameAppearances { get; init; }
}
