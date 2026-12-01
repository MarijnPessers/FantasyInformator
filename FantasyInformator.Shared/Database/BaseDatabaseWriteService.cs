using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using FantasyInformator.Shared.Mappers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseWriteService
{
    /// <summary>
    /// Saves <paramref name="models"/> in one transaction, each by its <see cref="SaveAction"/>, and updates a model to
    /// add when it's already in the table.
    /// </summary>
    Task SaveAll<TModel>(IEnumerable<TModel> models, CancellationToken cancellationToken)
        where TModel : class;
}

/// <summary>
/// Saves any model to its table with <see cref="SaveAll{TModel}"/>, so no model needs its own save method.
/// </summary>
public abstract class BaseDatabaseWriteService : IDatabaseWriteService
{
    /// <summary>
    /// The SaveAllAsync methods made so far, one per derived class and model, so each one is made only once.
    /// </summary>
    private static readonly ConcurrentDictionary<(Type Service, Type Model), Delegate> SaveAllAsyncMethods = new();

    /// <summary>
    /// Read as SaveAll + MethodInfo: data about the method <see cref="SaveAllAsync{TModel, TDatabaseModel}"/>.
    /// </summary>
    private static readonly MethodInfo SaveAllMethodInfo = typeof(BaseDatabaseWriteService)
        .GetMethod(nameof(SaveAllAsync), BindingFlags.Instance | BindingFlags.Public)!;

    /// <summary>
    /// Read as CreateInListFilter + MethodInfo: data about the method <see cref="CreateInListFilter{TValue}"/>.
    /// </summary>
    private static readonly MethodInfo CreateInListFilterMethodInfo = typeof(BaseDatabaseWriteService)
        .GetMethod(nameof(CreateInListFilter), BindingFlags.Static | BindingFlags.Public)!;

    /// <inheritdoc/>
    public Task SaveAll<TModel>(IEnumerable<TModel> models, CancellationToken cancellationToken)
        where TModel : class
    {
        // Takes the SaveAllAsync for TModel from the field SaveAllAsyncMethods, and makes it on first use.
        var saveAll = (Func<BaseDatabaseWriteService, IEnumerable<TModel>, CancellationToken, Task>)SaveAllAsyncMethods
            .GetOrAdd((GetType(), typeof(TModel)), _ => CreateSaveAllAsyncMethod<TModel>());

        return saveAll(this, models, cancellationToken);
    }

    /// <summary>
    /// Saves <paramref name="models"/> as <typeparamref name="TDatabaseModel"/>, and is public so
    /// <see cref="SaveAllMethodInfo"/> finds it among the public methods.
    /// </summary>
    public async Task SaveAllAsync<TModel, TDatabaseModel>(IEnumerable<TModel> models, CancellationToken cancellationToken)
        where TModel : class
        where TDatabaseModel : class
    {
        // Finds the mapper in the assembly of the derived class, because that project holds the mappers.
        var mapper = MapperLookup.Find<TModel, TDatabaseModel>(GetType().Assembly);
        var savedUtc = DateTime.UtcNow;

        // Maps every model that isn't skipped.
        var changes = models
            .Select(x => (Action: FindSaveAction(x), Model: x))
            .Where(x => x.Action is not SaveAction.Skip)
            .Select(x => (x.Action, DatabaseModel: mapper.Map(x.Model)))
            .ToList();

        await using var context = await CreateContextAsync(cancellationToken);

        // Turns off change detection, so EF saves only the listed models, not the models they link to.
        context.ChangeTracker.AutoDetectChangesEnabled = false;

        var primaryKeyProperties = FindPrimaryKeyProperties(context, typeof(TDatabaseModel));
        var databaseKeys = await FindDatabaseKeysAsync(
            context,
            [.. changes.Where(x => x.Action is SaveAction.Add).Select(x => x.DatabaseModel)],
            primaryKeyProperties,
            cancellationToken);

        foreach (var (action, databaseModel) in changes)
        {
            // A model to add that's already in the table gets that entry's primary key and is updated instead.
            if (databaseKeys.TryGetValue(databaseModel, out var databaseKey))
            {
                foreach (var (property, value) in primaryKeyProperties.Zip(databaseKey))
                {
                    property.SetValue(databaseModel, value);
                }

                Stage(context, SaveAction.Update, databaseModel, savedUtc);
                continue;
            }

            Stage(context, action, databaseModel, savedUtc);
        }

        _ = await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Creates the filter that keeps a database model when its <paramref name="property"/> is one of
    /// <paramref name="values"/>, and is public so <see cref="CreateInListFilterMethodInfo"/> finds it among the public
    /// methods.
    /// </summary>
    public static MethodCallExpression CreateInListFilter<TValue>(
        ParameterExpression databaseModel,
        PropertyInfo property,
        IEnumerable<object?> values)
    {
        var list = values.Cast<TValue>().Distinct().ToList();

        // Reads the values from the variable list, so EF sends them as parameters.
        Expression<Func<List<TValue>>> readList = () => list;

        return Expression.Call(
            typeof(Enumerable),
            nameof(Enumerable.Contains),
            [typeof(TValue)],
            readList.Body,
            Expression.Property(databaseModel, property));
    }

    /// <summary>
    /// Makes a new context for one save.
    /// </summary>
    protected abstract Task<DbContext> CreateContextAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the database model of <paramref name="modelType"/>, and throws when it has none.
    /// </summary>
    protected abstract Type FindDatabaseModel(Type modelType);

    /// <summary>
    /// Returns what the save does with <paramref name="model"/>.
    /// </summary>
    protected abstract SaveAction FindSaveAction(object model);

    /// <summary>
    /// Runs for each database model about to be added, to set what it gets besides its own fields.
    /// </summary>
    protected virtual void OnAdded(EntityEntry entry, DateTime savedUtc)
    {
        // By default an added database model only gets its own fields.
    }

    /// <summary>
    /// Runs for each database model about to be updated, to set what it gets besides its own fields, or to leave columns
    /// out.
    /// </summary>
    protected virtual void OnUpdated(EntityEntry entry, DateTime savedUtc)
    {
        // By default an updated database model only gets its own fields.
    }

    /// <summary>
    /// Returns the primary key properties of <paramref name="databaseModelType"/> in key order, and throws when
    /// <paramref name="context"/> has no table for it.
    /// </summary>
    private static List<PropertyInfo> FindPrimaryKeyProperties(DbContext context, Type databaseModelType) =>
    [
        .. (context.Model.FindEntityType(databaseModelType)
                ?? throw new InvalidOperationException(
                    $"{databaseModelType.Name} is not a table of {context.GetType().Name}."))
            .FindPrimaryKey()!.Properties.Select(x => x.PropertyInfo!),
    ];

    /// <summary>
    /// Returns the primary key of the entry in the table for each of <paramref name="newDatabaseModels"/> whose unique
    /// key is already there, and throws when the table has more than one unique key.
    /// </summary>
    private static async Task<Dictionary<TDatabaseModel, object?[]>> FindDatabaseKeysAsync<TDatabaseModel>(
        DbContext context,
        List<TDatabaseModel> newDatabaseModels,
        List<PropertyInfo> primaryKeyProperties,
        CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        var databaseKeys = new Dictionary<TDatabaseModel, object?[]>(ReferenceEqualityComparer.Instance);
        var uniqueKey = context.Model.FindEntityType(typeof(TDatabaseModel))?.GetIndexes().SingleOrDefault(x => x.IsUnique);

        if (newDatabaseModels.Count == 0 || uniqueKey is null)
        {
            return databaseKeys;
        }

        var uniqueKeyProperties = uniqueKey.Properties.Select(x => x.PropertyInfo!).ToList();

        var databaseModel = Expression.Parameter(typeof(TDatabaseModel), "x");

        // Joins one in-list filter per unique key property with AND.
        var filter = uniqueKeyProperties
            .Select(property => (Expression)CreateInListFilterMethodInfo
                .MakeGenericMethod(property.PropertyType)
                .Invoke(null, [databaseModel, property, newDatabaseModels.Select(x => property.GetValue(x))])!)
            .Aggregate(Expression.AndAlso);

        // Only the primary keys are needed, so the entries aren't tracked.
        var databaseKeysByUniqueKey = (await context.Set<TDatabaseModel>()
                .AsNoTracking()
                .Where(Expression.Lambda<Func<TDatabaseModel, bool>>(filter, databaseModel))
                .ToListAsync(cancellationToken))
            .ToDictionary(
                x => GetPropertyValues(x, uniqueKeyProperties),
                x => GetPropertyValues(x, primaryKeyProperties),
                PropertyValuesComparer.Instance);

        // Keeps only the entries that match one model on every unique key value.
        foreach (var newDatabaseModel in newDatabaseModels)
        {
            if (databaseKeysByUniqueKey.TryGetValue(
                GetPropertyValues(newDatabaseModel, uniqueKeyProperties),
                out var databaseKey))
            {
                databaseKeys[newDatabaseModel] = databaseKey;
            }
        }

        return databaseKeys;
    }

    /// <summary>
    /// Returns the values of <paramref name="properties"/> in <paramref name="databaseModel"/>, in the same order.
    /// </summary>
    private static object?[] GetPropertyValues(object databaseModel, List<PropertyInfo> properties) =>
        [.. properties.Select(x => x.GetValue(databaseModel))];

    /// <summary>
    /// Makes the <see cref="SaveAllAsync{TModel, TDatabaseModel}"/> for <typeparamref name="TModel"/> and its database
    /// model.
    /// </summary>
    private Func<BaseDatabaseWriteService, IEnumerable<TModel>, CancellationToken, Task> CreateSaveAllAsyncMethod<TModel>()
        where TModel : class =>
        SaveAllMethodInfo
            .MakeGenericMethod(typeof(TModel), FindDatabaseModel(typeof(TModel)))
            .CreateDelegate<Func<BaseDatabaseWriteService, IEnumerable<TModel>, CancellationToken, Task>>();

    private void Stage(DbContext context, SaveAction action, object databaseModel, DateTime savedUtc)
    {
        var entry = context.Entry(databaseModel);

        switch (action)
        {
            case SaveAction.Add:
                entry.State = EntityState.Added;
                OnAdded(entry, savedUtc);
                break;
            case SaveAction.Update:
                entry.State = EntityState.Modified;
                OnUpdated(entry, savedUtc);
                break;
            case SaveAction.Delete:
                entry.State = EntityState.Deleted;
                break;
            case SaveAction.Skip:
                break;
            default:
                // Any other action is not saved.
                break;
        }
    }

    /// <summary>
    /// Makes two lists of values equal when they hold the same values in the same order, so a dictionary finds a key by
    /// its values.
    /// </summary>
    private sealed class PropertyValuesComparer : IEqualityComparer<object?[]>
    {
        public static PropertyValuesComparer Instance { get; } = new();

        /// <inheritdoc/>
        public bool Equals(object?[]? x, object?[]? y) =>
            ReferenceEquals(x, y) || (x is not null && y is not null && x.SequenceEqual(y));

        /// <inheritdoc/>
        public int GetHashCode(object?[] obj)
        {
            var hash = new HashCode();

            foreach (var value in obj)
            {
                hash.Add(value);
            }

            return hash.ToHashCode();
        }
    }
}
