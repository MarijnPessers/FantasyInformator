using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Attributes;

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
    Task<List<Player>?> GetAllPlayersAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Imports, saves and gets players.
/// </summary>
public class PlayerLogic(
    ISleeperPlayerService sleeperPlayerService,
    IDatabasePlayerService databasePlayerService) : IPlayerLogic
{
    /// <inheritdoc/>
    [RunParallel(false)]
    public async Task<bool> ImportAllPlayersAsync(CancellationToken cancellationToken)
    {
        if (await sleeperPlayerService.GetPlayersAsync(cancellationToken) is not { } importedPlayers
            || !await databasePlayerService.SaveAllAsync(importedPlayers, cancellationToken))
        {
            return false;
        }

        sleeperPlayerService.CleanUpLimitedCallData(importedPlayers.CallerName);

        return true;
    }

    // Unused: kept as an example.
    /// <inheritdoc/>
    [RunParallel(true)]
    public Task<List<Player>?> GetAllPlayersAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
