using AppPlayer = FantasyInformator.Domain.Players;

namespace FantasyInformator.Logic.Services.Players;

public interface IPlayerLogic
{
    /// <summary>
    /// Fetches the players from Sleeper, saves them and returns all players, or the players from the database when no
    /// new list can be fetched, or null when that fails too.
    /// </summary>
    Task<List<AppPlayer.Player>?> FetchAllPlayersAsync(CancellationToken cancellationToken);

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
    public Task<List<AppPlayer.Player>?> FetchAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <inheritdoc/>
    public Task<List<AppPlayer.Player>?> LoadAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
