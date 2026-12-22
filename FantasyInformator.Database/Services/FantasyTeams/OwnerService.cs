using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Database.Services.FantasyTeams;

/// <summary>
/// The database service for owners.
/// </summary>
public interface IOwnerService : IEntityService<Owner>;

internal class OwnerService(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService,
    IDatabaseModelComparer databaseModelComparer,
    ILastApiCallService lastApiCallService,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard)
    : EntityService<Owner, OwnerDb>(
        databaseReadService,
        databaseWriteService,
        databaseModelComparer,
        lastApiCallService,
        limitedCallRegister,
        noticeBoard),
    IOwnerService
{
    /// <inheritdoc/>
    protected override IEnumerable<Owner> Map(IEnumerable<OwnerDb> databaseModels) =>
        databaseModels.Map();

    /// <inheritdoc/>
    protected override IEnumerable<OwnerDb> Map(IEnumerable<Owner> models) =>
        models.Map();

    /// <inheritdoc/>
    protected override IEnumerable<OwnerDb> Map(IEnumerable<Owner> models, EntityMapContext context) =>
        models.Map(context);
}
