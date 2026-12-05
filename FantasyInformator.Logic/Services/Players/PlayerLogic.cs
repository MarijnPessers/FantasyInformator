using AppPlayer = FantasyInformator.Domain.Players;

namespace FantasyInformator.Logic.Services.Players;

public interface IPlayerLogic
{
    /// <summary>
    /// Imports the players from Sleeper and saves them, and returns false when that fails.
    /// </summary>
    Task<bool> ImportAllPlayersAsync(CancellationToken cancellationToken);

    // Unused: kept as an example.
    /// <summary>
    /// Returns all players from the database without importing, or null when that fails.
    /// </summary>
    Task<List<AppPlayer.Player>?> GetAllPlayersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Imports, saves and gets players.
/// </summary>
public class PlayerLogic(ISleeperPlayerService sleeperPlayerService) : IPlayerLogic
{
    /// <inheritdoc/>
    public async Task<bool> ImportAllPlayersAsync(CancellationToken cancellationToken) =>
        await sleeperPlayerService.GetPlayersAsync(cancellationToken) is (var players, var timestamp)
            ? throw new NotImplementedException($"Step 16: save {players.Count} players from {timestamp:O}.")
            : false;

    // Unused: kept as an example.
    /// <inheritdoc/>
    public Task<List<AppPlayer.Player>?> GetAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
