using FantasyInformator.Database.Models.Players;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>
{
    /// <summary>
    /// Saves <paramref name="players"/> and <paramref name="timestamp"/> as the last-call time of the players call, and
    /// returns false with a notice pinned when that fails.
    /// </summary>
    /// <param name="timestamp">The UTC time of the players' data.</param>
    Task<bool> SaveAllAsync(IReadOnlyList<Player> players, DateTime timestamp, CancellationToken cancellationToken);
}

internal class PlayerService(IDatabaseReadService databaseReadService, IDatabaseWriteService databaseWriteService)
    : EntityService<Player, PlayerDb>(databaseReadService, databaseWriteService), IPlayerService
{
    /// <inheritdoc/>
    public Task<bool> SaveAllAsync(
        IReadOnlyList<Player> players,
        DateTime timestamp,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException($"Steps 17 to 22: save {players.Count} players from {timestamp:O}.");

    /// <inheritdoc/>
    protected override IEnumerable<Player> CreateModels(IEnumerable<PlayerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> CreateDatabaseModels(IEnumerable<Player> models) =>
        models.Map();
}
