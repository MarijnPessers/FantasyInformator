using FantasyInformator.Domain.Administration;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// Saves players together with the time of their Sleeper call.
/// </summary>
internal interface IPlayerWriteService
{
    /// <summary>
    /// Saves the players and the time of their Sleeper call in one transaction, so either both are saved or neither
    /// is.
    /// </summary>
    Task SaveAllAsync(List<Player> players, LastSleeperCall lastSleeperCall, CancellationToken cancellationToken);
}

/// <summary>
/// Saves players together with the time of their Sleeper call.
/// </summary>
internal class PlayerWriteService : IPlayerWriteService
{
    /// <inheritdoc/>
    public Task SaveAllAsync(
        List<Player> players,
        LastSleeperCall lastSleeperCall,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
