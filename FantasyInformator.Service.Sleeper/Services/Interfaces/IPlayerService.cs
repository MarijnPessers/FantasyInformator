using FantasyInformator.Domain.Players;

namespace FantasyInformator.Service.Sleeper.Services.Interfaces;

/// <summary>
/// Gets players with their player positions from Sleeper, with links that hold only their key.
/// </summary>
public interface IPlayerService
{
    /// <summary>
    /// Gets every NFL player, which Sleeper allows once a day at most, with the time of the data, or null when that
    /// fails.
    /// </summary>
    Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetPlayersAsync(CancellationToken)"/>
    Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync() =>
        GetPlayersAsync(CancellationToken.None);
}
