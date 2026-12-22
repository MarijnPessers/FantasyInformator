using System.Linq.Expressions;
using System.Reflection;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseWriteService
{
    /// <summary>
    /// Adds, updates and deletes the given database models; returns false when that fails.
    /// </summary>
    Task<bool> SaveAllAsync<TDatabaseModel>(
        IReadOnlyList<TDatabaseModel> databaseModelsToAdd,
        IReadOnlyList<TDatabaseModel> databaseModelsToUpdate,
        IReadOnlyList<TDatabaseModel> databaseModelsToDelete,
        CancellationToken cancellationToken)
        where TDatabaseModel : class;
}

/// <summary>
/// Saves any database model to its table with <see cref="SaveAllAsync{TDatabaseModel}"/>, so no database model needs its
/// own save method.
/// </summary>
public abstract class BaseDatabaseWriteService(INoticeBoard noticeBoard) : IDatabaseWriteService
{
    /// <summary>
    /// Read as CreateInListFilter + MethodInfo: data about the method <see cref="CreateInListFilter{TValue}"/>.
    /// </summary>
    private static readonly MethodInfo CreateInListFilterMethodInfo = typeof(BaseDatabaseWriteService)
        .GetMethod(nameof(CreateInListFilter), BindingFlags.Static | BindingFlags.Public)!;

    /// <inheritdoc/>
    public Task<bool> SaveAllAsync<TDatabaseModel>(
        IReadOnlyList<TDatabaseModel> databaseModelsToAdd,
        IReadOnlyList<TDatabaseModel> databaseModelsToUpdate,
        IReadOnlyList<TDatabaseModel> databaseModelsToDelete,
        CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        return ExternalCallHandler.RunCommandAsync(SaveAllAsync, this, noticeBoard, cancellationToken);

        async Task<bool> SaveAllAsync(CancellationToken token)
        {
            var savedUtc = DateTime.UtcNow;

            await using var context = await CreateContextAsync(token);

            // Turns off change detection, so EF saves only the listed database models, not their navigation properties.
            context.ChangeTracker.AutoDetectChangesEnabled = false;

            var primaryKeyProperties = FindPrimaryKeyProperties(context, typeof(TDatabaseModel));
            var databaseKeys = await FindDatabaseKeysAsync(context, databaseModelsToAdd, primaryKeyProperties, token);

            StageAdds(context, databaseModelsToAdd, databaseKeys, primaryKeyProperties, savedUtc);
            StageAll(context, SaveAction.Update, databaseModelsToUpdate, savedUtc);
            StageAll(context, SaveAction.Delete, databaseModelsToDelete, savedUtc);

            _ = await context.SaveChangesAsync(token);

            return true;
        }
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
        IReadOnlyList<TDatabaseModel> newDatabaseModels,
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
    /// Stages each of <paramref name="databaseModelsToAdd"/> as added; one that's already in the table gets that entry's
    /// primary key and is updated.
    /// </summary>
    private void StageAdds<TDatabaseModel>(
        DbContext context,
        IReadOnlyList<TDatabaseModel> databaseModelsToAdd,
        Dictionary<TDatabaseModel, object?[]> databaseKeys,
        List<PropertyInfo> primaryKeyProperties,
        DateTime savedUtc)
        where TDatabaseModel : class
    {
        foreach (var databaseModel in databaseModelsToAdd)
        {
            if (databaseKeys.TryGetValue(databaseModel, out var databaseKey))
            {
                foreach (var (property, value) in primaryKeyProperties.Zip(databaseKey))
                {
                    property.SetValue(databaseModel, value);
                }

                Stage(context, SaveAction.Update, databaseModel, savedUtc);
                continue;
            }

            Stage(context, SaveAction.Add, databaseModel, savedUtc);
        }
    }

    /// <summary>
    /// Stages each of <paramref name="databaseModels"/> with <paramref name="action"/>.
    /// </summary>
    private void StageAll(DbContext context, SaveAction action, IEnumerable<object> databaseModels, DateTime savedUtc)
    {
        foreach (var databaseModel in databaseModels)
        {
            Stage(context, action, databaseModel, savedUtc);
        }
    }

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
