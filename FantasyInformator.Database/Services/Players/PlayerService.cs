using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Database.Services.Players;

/// <summary>
/// The database service for players.
/// </summary>
public interface IPlayerService : IEntityService<Player>;

internal class PlayerService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IDatabaseModelComparer databaseModelComparer,
    ILastApiCallService lastApiCallService,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard)
    : EntityService<Player, PlayerDb>(
        databaseReadService,
        databaseWriteService,
        databaseModelComparer,
        lastApiCallService,
        limitedCallRegister,
        noticeBoard),
    IPlayerService
{
    /// <inheritdoc/>
    protected override IEnumerable<Player> Map(IEnumerable<PlayerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> Map(IEnumerable<Player> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<PlayerDb> Map(IEnumerable<Player> models, EntityMapContext context) =>
        models.Map(context);
}
