using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models;
using FantasyInformator.Domain;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FantasyInformator.Database.Services;

/// <summary>
/// Saves any model to this database by its tracking state: New is added, Pending updated, Deleted removed and Unchanged
/// skipped.
/// </summary>
internal sealed class DatabaseWriteService(IDbContextFactory<FantasyInformatorDbContext> contextFactory)
    : BaseDatabaseWriteService
{
    /// <inheritdoc/>
    protected override async Task<DbContext> CreateContextAsync(CancellationToken cancellationToken) =>
        await contextFactory.CreateDbContextAsync(cancellationToken);

    /// <inheritdoc/>
    protected override Type FindDatabaseModel(Type modelType) =>
        DatabaseModelTypes.Find(modelType);

    /// <inheritdoc/>
    protected override SaveAction FindSaveAction(object model) => model switch
    {
        BaseEntity { State: TrackingState.New } => SaveAction.Add,
        BaseEntity { State: TrackingState.Pending } => SaveAction.Update,
        BaseEntity { State: TrackingState.Deleted } => SaveAction.Delete,
        _ => SaveAction.Skip,
    };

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
