using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FantasyInformator.Database.Services;

/// <summary>
/// Saves any database model to this database by its save action, and sets the created and updated time.
/// </summary>
internal sealed class DatabaseWriteService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    INoticeBoard noticeBoard) : BaseDatabaseWriteService(noticeBoard)
{
    /// <inheritdoc/>
    protected override async Task<DbContext> CreateContextAsync(CancellationToken cancellationToken) =>
        await contextFactory.CreateDbContextAsync(cancellationToken);

    /// <inheritdoc/>
    protected override void OnAdded(EntityEntry entry, DateTime savedUtc)
    {
        entry.Property(nameof(BaseEntityDb.CreatedUtc)).CurrentValue = savedUtc;
        entry.Property(nameof(BaseEntityDb.UpdatedUtc)).CurrentValue = savedUtc;
    }

    /// <inheritdoc/>
    protected override void OnUpdated(EntityEntry entry, DateTime savedUtc)
    {
        entry.Property(nameof(BaseEntityDb.UpdatedUtc)).CurrentValue = savedUtc;

        // Leaves the created time out, so the one in the table stays.
        entry.Property(nameof(BaseEntityDb.CreatedUtc)).IsModified = false;
    }
}
