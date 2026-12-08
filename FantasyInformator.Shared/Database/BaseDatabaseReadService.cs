using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseReadService
{
    /// <summary>
    /// Gets every <typeparamref name="TDatabaseModel"/> from its table, without the database models it links to.
    /// </summary>
    Task<IEnumerable<TDatabaseModel>> GetAll<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class;
}

/// <summary>
/// Gets any database model from its table with <see cref="GetAll{TDatabaseModel}"/>, so no database model needs its own
/// get method.
/// </summary>
public abstract class BaseDatabaseReadService : IDatabaseReadService
{
    /// <inheritdoc/>
    public async Task<IEnumerable<TDatabaseModel>> GetAll<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        await using var context = await CreateContextAsync(cancellationToken);

        // Reads without tracking, so it's faster; nothing read here is saved back.
        return await context.Set<TDatabaseModel>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Makes a new context for one read.
    /// </summary>
    protected abstract Task<DbContext> CreateContextAsync(CancellationToken cancellationToken);
}
