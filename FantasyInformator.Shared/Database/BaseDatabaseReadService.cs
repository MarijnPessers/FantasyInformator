using System.Collections.Concurrent;
using System.Reflection;
using FantasyInformator.Shared.Mappers;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseReadService
{
    /// <summary>
    /// Reads every <typeparamref name="TModel"/> from its table, without the models it links to.
    /// </summary>
    Task<IEnumerable<TModel>> ReadAll<TModel>(CancellationToken cancellationToken)
        where TModel : class;
}

/// <summary>
/// Reads any model from its table with <see cref="ReadAll{TModel}"/>, so no model needs its own read method.
/// </summary>
public abstract class BaseDatabaseReadService : IDatabaseReadService
{
    /// <summary>
    /// The ReadAllAsync methods made so far, one per derived class and model, so each one is made only once.
    /// </summary>
    private static readonly ConcurrentDictionary<(Type Service, Type Model), Delegate> ReadAllAsyncMethods = new();

    /// <summary>
    /// Read as ReadAll + MethodInfo: data about the method <see cref="ReadAllAsync{TModel, TDatabaseModel}"/>.
    /// </summary>
    private static readonly MethodInfo ReadAllMethodInfo = typeof(BaseDatabaseReadService)
        .GetMethod(nameof(ReadAllAsync), BindingFlags.Instance | BindingFlags.Public)!;

    /// <inheritdoc/>
    public Task<IEnumerable<TModel>> ReadAll<TModel>(CancellationToken cancellationToken)
        where TModel : class
    {
        // Takes the ReadAllAsync for TModel from the field ReadAllAsyncMethods, and makes it on first use.
        var readAll = (Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>>)ReadAllAsyncMethods
            .GetOrAdd((GetType(), typeof(TModel)), _ => CreateReadAllAsyncMethod<TModel>());

        return readAll(this, cancellationToken);
    }

    /// <summary>
    /// Reads every <typeparamref name="TDatabaseModel"/> from its table as a <typeparamref name="TModel"/>, and is public
    /// so <see cref="ReadAllMethodInfo"/> finds it among the public methods.
    /// </summary>
    public async Task<IEnumerable<TModel>> ReadAllAsync<TModel, TDatabaseModel>(CancellationToken cancellationToken)
        where TModel : class
        where TDatabaseModel : class
    {
        var list = await GetAllAsync<TDatabaseModel>(cancellationToken);

        // Finds the mapper in the assembly of the derived class, because that project holds the mappers.
        var mapper = MapperLookup.Find<TModel, TDatabaseModel>(GetType().Assembly);

        return mapper.Map(list);
    }

    /// <summary>
    /// Makes a new context for one read.
    /// </summary>
    protected abstract Task<DbContext> CreateContextAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the database model of <paramref name="modelType"/>, and throws when it has none.
    /// </summary>
    protected abstract Type FindDatabaseModel(Type modelType);

    /// <summary>
    /// Makes the <see cref="ReadAllAsync{TModel, TDatabaseModel}"/> for <typeparamref name="TModel"/> and its database
    /// model.
    /// </summary>
    private Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>> CreateReadAllAsyncMethod<TModel>()
        where TModel : class =>
        ReadAllMethodInfo
            .MakeGenericMethod(typeof(TModel), FindDatabaseModel(typeof(TModel)))
            .CreateDelegate<Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>>>();

    /// <summary>
    /// Reads every <typeparamref name="TDatabaseModel"/> from its table, without the models it links to.
    /// </summary>
    private async Task<List<TDatabaseModel>> GetAllAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        await using var context = await CreateContextAsync(cancellationToken);

        // Reads without tracking, so it's faster; nothing read here is saved back.
        return await context.Set<TDatabaseModel>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
