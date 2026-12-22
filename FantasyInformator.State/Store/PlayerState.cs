using FantasyInformator.Domain.Enums;
using FantasyInformator.Domain.Players;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the players.
/// </summary>
public sealed partial class PlayerState : State<PlayerState>
{
    [CloneShared]
    public List<Player> Players { get; private set; } = [];

    /// <inheritdoc/>
    public override void Initialize() =>
        Players = [];

    private void ReplacePlayers(List<Player> players)
    {
        // Marks each player Unchanged, because these players are already saved.
        players.ForEach(player => player.State = TrackingState.Unchanged);
        Players = players;
    }
}
