using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Scoring;

namespace FantasyInformator.Domain.Players;

/// <summary>
/// An NFL player, with their positions, game appearances, rostered players and season stats.
/// </summary>
public class Player : BaseEntity
{
    public required string ExternalId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid? CurrentNflTeamId { get; set; }

    public NflTeam? CurrentNflTeam { get; set; }

    public InjuryStatus InjuryStatus { get; set; }

    public bool IsIrEligible =>
        InjuryStatus is InjuryStatus.IR or InjuryStatus.PUP or InjuryStatus.OUT;

    public List<PlayerPosition>? PlayerPositions { get; init; }

    public List<GameAppearance>? GameAppearances { get; init; }

    public List<RosteredPlayer>? RosteredPlayers { get; init; }

    public List<PlayerSeasonStats>? PlayerSeasonStats { get; init; }
}
