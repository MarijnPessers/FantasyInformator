namespace FantasyInformator.Domain.Players;

/// <summary>
/// A position a player plays.
/// </summary>
public class PlayerPosition : BaseEntity
{
    public Guid PlayerId { get; set; }

    public Player? Player { get; set; }

    public Guid PositionId { get; set; }

    public Position? Position { get; set; }
}
