using AppPlayer = FantasyInformator.Domain.Players;

namespace FantasyInformator.Logic.Services.Players;

public interface IPlayerLogic
{
    /// <summary>
    /// Fetches the players from Sleeper and saves them, and returns false when that fails.
    /// </summary>
    Task<bool> FetchAllPlayersAsync(CancellationToken cancellationToken);

    // Unused: kept as an example.
    /// <summary>
    /// Returns all players from the database without fetching, or null when that fails.
    /// </summary>
    Task<List<AppPlayer.Player>?> LoadAllPlayersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Fetches, saves and loads players.
/// </summary>
public class PlayerLogic(ISleeperPlayerService sleeperPlayerService) : IPlayerLogic
{
    /// <inheritdoc/>
    public async Task<bool> FetchAllPlayersAsync(CancellationToken cancellationToken)
    {
        var players = await sleeperPlayerService.GetPlayersAsync(cancellationToken);

        if (players is null)
        {
            return false;
        }

        throw new NotImplementedException();
    }

    // Unused: kept as an example.
    /// <inheritdoc/>
    public Task<List<AppPlayer.Player>?> LoadAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
