using FantasyInformator.Database.Context;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Services;

/// <summary>
/// Reads any database model from this database.
/// </summary>
internal sealed class DatabaseReadService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    INoticeBoard noticeBoard) : BaseDatabaseReadService(noticeBoard)
{
    /// <inheritdoc/>
    protected override async Task<DbContext> CreateContextAsync(CancellationToken cancellationToken) =>
        await contextFactory.CreateDbContextAsync(cancellationToken);
}
