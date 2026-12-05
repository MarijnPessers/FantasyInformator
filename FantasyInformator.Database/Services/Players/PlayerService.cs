using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>
{
}

internal class PlayerService(IDatabaseReadService databaseReadService)
    : EntityService<Player>(databaseReadService), IPlayerService
{
}
