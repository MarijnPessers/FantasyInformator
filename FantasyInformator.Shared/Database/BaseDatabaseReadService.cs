using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseReadService
{
    /// <summary>
    /// Gets every <typeparamref name="TDatabaseModel"/> from its table, without the database models it links to, or
    /// <see langword="null"/> with a notice pinned when the read gives a database error, times out or is cancelled.
    /// </summary>
    Task<IEnumerable<TDatabaseModel>?> GetAllAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class;
}

/// <summary>
/// Gets any database model from its table with <see cref="GetAllAsync{TDatabaseModel}"/>, so no database model needs its
/// own get method.
/// </summary>
public abstract class BaseDatabaseReadService(INoticeBoard noticeBoard) : IDatabaseReadService
{
    /// <inheritdoc/>
    public Task<IEnumerable<TDatabaseModel>?> GetAllAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        return ExternalCallHandler.GetAsync(GetAllAsync, this, noticeBoard, cancellationToken);

        async Task<IEnumerable<TDatabaseModel>> GetAllAsync(CancellationToken token)
        {
            await using var context = await CreateContextAsync(token);

            // Reads without tracking, so it's faster; nothing read here is saved back.
            return await context.Set<TDatabaseModel>()
                .AsNoTracking()
                .ToListAsync(token);
        }
    }

    /// <summary>
    /// Makes a new context for one read.
    /// </summary>
    protected abstract Task<DbContext> CreateContextAsync(CancellationToken cancellationToken);
}
