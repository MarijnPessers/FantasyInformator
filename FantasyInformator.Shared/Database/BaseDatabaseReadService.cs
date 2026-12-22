using FantasyInformator.Shared.Database.Helpers;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FantasyInformator.Shared.Database;

public interface IDatabaseReadService
{
    /// <summary>
    /// Gets every <typeparamref name="TDatabaseModel"/> from its table, or <see langword="null"/> when the read fails.
    /// </summary>
    Task<IEnumerable<TDatabaseModel>?> GetAllAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class;

    /// <summary>
    /// Gets the Id of each unique key in the referenced tables, or <see langword="null"/> when the read fails.
    /// </summary>
    Task<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>?>
        GetKeyMappingsAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class;
}

/// <summary>
/// Gets database models and foreign keys from the database.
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

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>?>
        GetKeyMappingsAsync<TDatabaseModel>(CancellationToken cancellationToken)
        where TDatabaseModel : class
    {
        // Runs the read below wrapped, so a timeout or database error pins a notice and returns null.
        return ExternalCallHandler.GetAsync(GetKeyMappingsAsync, this, noticeBoard, cancellationToken);

        async Task<IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>>> GetKeyMappingsAsync(
            CancellationToken token)
        {
            // A new database context for this read.
            await using var context = await CreateContextAsync(token);

            var tableDefinition = GetTableDefinition(context, typeof(TDatabaseModel));

            Dictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings = [];
            foreach (var referencedTableDefinition in GetReferencedTableDefinitions(tableDefinition.GetForeignKeys()))
            {
                keyMappings[referencedTableDefinition.ClrType] =
                    await GetKeyMappingForTableAsync(context, referencedTableDefinition, token);
            }

            return keyMappings;
        }
    }

    /// <summary>
    /// Makes a new context for one read.
    /// </summary>
    protected abstract Task<DbContext> CreateContextAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Id of every entry in a table by its unique key.
    /// </summary>
    private static async Task<IReadOnlyDictionary<string, Guid>> GetKeyMappingForTableAsync(
        DbContext context,
        IEntityType tableDefinition,
        CancellationToken cancellationToken)
    {
        var uniqueKeyProperties = GetUniqueKeyProperties(tableDefinition);
        var primaryKeyProperty = GetPrimaryKeyProperty(tableDefinition);

        // Does the same as context.Set, but for a table that is only known while running.
        var databaseModels = (IQueryable<object>)typeof(DbContext)
            .GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
            .MakeGenericMethod(tableDefinition.ClrType)
            .Invoke(context, null)!;

        return await databaseModels.ToDictionaryAsync(
            databaseModel => GetUniqueKey(databaseModel, uniqueKeyProperties),
            databaseModel => GetPrimaryKey(databaseModel, primaryKeyProperty),
            cancellationToken);
    }

    /// <summary>
    /// Returns the unique key of a database model as one text.
    /// </summary>
    private static string GetUniqueKey(object databaseModel, IReadOnlyList<IProperty> uniqueKeyProperties) =>
        UniqueKeyHelper.ConcatenateFields(
            uniqueKeyProperties.Select(property => property.PropertyInfo!.GetValue(databaseModel)));

    /// <summary>
    /// Returns the Id of a database model.
    /// </summary>
    private static Guid GetPrimaryKey(object databaseModel, IProperty primaryKeyProperty) =>
        (Guid)primaryKeyProperty.PropertyInfo!.GetValue(databaseModel)!;

    /// <summary>
    /// Returns the properties that make up the unique key of a table.
    /// </summary>
    private static IReadOnlyList<IProperty> GetUniqueKeyProperties(IEntityType tableDefinition) =>
        [.. tableDefinition.GetIndexes().Single(index => index.IsUnique).Properties.Cast<IProperty>()];

    /// <summary>
    /// Returns the property that holds the Id of a table.
    /// </summary>
    private static IProperty GetPrimaryKeyProperty(IEntityType tableDefinition) =>
        tableDefinition.FindPrimaryKey()!.Properties.Single();

    /// <summary>
    /// Returns the table definition that belongs to a class, and throws when there is none.
    /// </summary>
    private static IEntityType GetTableDefinition(DbContext context, Type databaseModelType) =>
        context.Model.FindEntityType(databaseModelType)
            ?? throw new InvalidOperationException(
                $"{databaseModelType.Name} is not a table of {context.GetType().Name}.");

    /// <summary>
    /// Returns the definitions of the tables that foreign keys refer to, and of those needed for their unique keys.
    /// </summary>
    private static IEnumerable<IEntityType> GetReferencedTableDefinitions(IEnumerable<IForeignKey> foreignKeys) =>
        foreignKeys
            .Select(foreignKey => foreignKey.PrincipalEntityType)
            .SelectMany(tableDefinition =>
                GetReferencedTableDefinitions(GetForeignKeysInUniqueKey(tableDefinition)).Prepend(tableDefinition))
            .Distinct();

    /// <summary>
    /// Returns the foreign keys in a table's unique key.
    /// </summary>
    private static IEnumerable<IForeignKey> GetForeignKeysInUniqueKey(IEntityType tableDefinition) =>
        GetUniqueKeyProperties(tableDefinition).SelectMany(property => property.GetContainingForeignKeys());
}
