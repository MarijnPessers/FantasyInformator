using AppPlayer = FantasyInformator.Domain.Players;

namespace FantasyInformator.Logic.Services.Players;

public interface IPlayerLogic
{
    /// <summary>
    /// Fetches the players from Sleeper and saves them, and returns false when that fails.
    /// </summary>
    Task<bool> FetchAllPlayersAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns all players from the database without fetching, or null when that fails.
    /// </summary>
    Task<List<AppPlayer.Player>?> LoadAllPlayersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Fetches, saves and loads players.
/// </summary>
public class PlayerLogic : IPlayerLogic
{
    /// <inheritdoc/>
    public Task<bool> FetchAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <inheritdoc/>
    public Task<List<AppPlayer.Player>?> LoadAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
