using System.Collections.Concurrent;
using System.Reflection;
using FantasyInformator.Shared.Mappers;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseReadService
{
    /// <summary>
    /// Gets every <typeparamref name="TModel"/> from its table, without the models it links to.
    /// </summary>
    Task<IEnumerable<TModel>> GetAll<TModel>(CancellationToken cancellationToken)
        where TModel : class;
}

/// <summary>
/// Gets any model from its table with <see cref="GetAll{TModel}"/>, so no model needs its own get method.
/// </summary>
public abstract class BaseDatabaseReadService : IDatabaseReadService
{
    /// <summary>
    /// The GetAllAsync methods made so far, one per derived class and model, so each one is made only once.
    /// </summary>
    private static readonly ConcurrentDictionary<(Type Service, Type Model), Delegate> GetAllAsyncMethods = new();

    /// <summary>
    /// Read as GetAll + MethodInfo: data about the method <see cref="GetAllAsync{TModel, TDatabaseModel}"/>.
    /// </summary>
    private static readonly MethodInfo GetAllMethodInfo = typeof(BaseDatabaseReadService)
        .GetMethod(nameof(GetAllAsync), BindingFlags.Instance | BindingFlags.Public)!;

    /// <inheritdoc/>
    public Task<IEnumerable<TModel>> GetAll<TModel>(CancellationToken cancellationToken)
        where TModel : class
    {
        // Takes the GetAllAsync for TModel from the field GetAllAsyncMethods, and makes it on first use.
        var getAll = (Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>>)GetAllAsyncMethods
            .GetOrAdd((GetType(), typeof(TModel)), _ => CreateGetAllAsyncMethod<TModel>());

        return getAll(this, cancellationToken);
    }

    /// <summary>
    /// Gets every <typeparamref name="TDatabaseModel"/> from its table as a <typeparamref name="TModel"/>, and is
    /// public so <see cref="GetAllMethodInfo"/> finds it among the public methods.
    /// </summary>
    public async Task<IEnumerable<TModel>> GetAllAsync<TModel, TDatabaseModel>(CancellationToken cancellationToken)
        where TModel : class
        where TDatabaseModel : class
    {
        var list = await GetAllDatabaseModelsAsync<TDatabaseModel>(cancellationToken);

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
    /// Makes the <see cref="GetAllAsync{TModel, TDatabaseModel}"/> for <typeparamref name="TModel"/> and its database
    /// model.
    /// </summary>
    private Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>> CreateGetAllAsyncMethod<TModel>()
        where TModel : class =>
        GetAllMethodInfo
            .MakeGenericMethod(typeof(TModel), FindDatabaseModel(typeof(TModel)))
            .CreateDelegate<Func<BaseDatabaseReadService, CancellationToken, Task<IEnumerable<TModel>>>>();

    /// <summary>
    /// Gets every <typeparamref name="TDatabaseModel"/> from its table, without the models it links to.
    /// </summary>
    private async Task<List<TDatabaseModel>> GetAllDatabaseModelsAsync<TDatabaseModel>(
        CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        await using var context = await CreateContextAsync(cancellationToken);

        // Reads without tracking, so it's faster; nothing read here is saved back.
        return await context.Set<TDatabaseModel>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
