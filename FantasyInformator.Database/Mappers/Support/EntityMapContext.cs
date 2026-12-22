using System.Reflection;
using FantasyInformator.Database.Models;
using FantasyInformator.Domain;
using FantasyInformator.Shared.Database.Helpers;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Database.Mappers.Support;

/// <summary>
/// What a mapper needs to map a model to its database model, or back.
/// </summary>
/// <param name="keyMappings">Per referenced table, the foreign key of each entry by its unique key.</param>
internal sealed class EntityMapContext(
    IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings) : MapContext
{
    private readonly HashSet<Guid> _foundIds = [];

    public EntityMapContext()
        : this(new Dictionary<Type, IReadOnlyDictionary<string, Guid>>())
    {
    }

    /// <summary>
    /// The unique keys that are not in the database, per table.
    /// </summary>
    public Dictionary<Type, HashSet<string>> MissingUniqueKeysByReferencedTable { get; } = [];

    /// <summary>
    /// Returns the Id that belongs to a unique key, and remembers the unique key when it isn't in the database.
    /// </summary>
    /// <param name="uniqueKeyValues">The parts of the unique key, in the order of the table definition.</param>
    public Guid? FindId<TDatabaseModel>(params object?[] uniqueKeyValues)
        where TDatabaseModel : BaseEntityDb
    {
        var keyMapping = GetKeyMapping(typeof(TDatabaseModel));

        if (Array.Exists(uniqueKeyValues, value => value is null) || keyMapping is null)
        {
            return null;
        }

        var uniqueKey = UniqueKeyHelper.ConcatenateFields(uniqueKeyValues);

        if (keyMapping.TryGetValue(uniqueKey, out var id))
        {
            _ = _foundIds.Add(id);

            return id;
        }

        RememberMissingUniqueKey(typeof(TDatabaseModel), uniqueKey);

        return null;
    }

    /// <inheritdoc/>
    protected override bool IsNavigationProperty(Type type) =>
        typeof(BaseEntity).IsAssignableFrom(type) || typeof(BaseEntityDb).IsAssignableFrom(type);

    /// <inheritdoc/>
    protected override void OnCopied(object source, object target)
    {
        if (source is BaseEntityDb sourceDatabaseModel && target is BaseEntity targetModel)
        {
            _ = targetModel.MapBase(sourceDatabaseModel);
        }
        else if (source is BaseEntity sourceModel && target is BaseEntityDb targetDatabaseModel)
        {
            _ = targetDatabaseModel.MapBase(sourceModel);
        }
        else
        {
            // Any other pair gets only its own fields.
        }
    }

    /// <inheritdoc/>
    protected override void FillNavigationProperty(object target, PropertyInfo navigationProperty, object modelCopy)
    {
        var foreignKey = target.GetType().GetProperty($"{navigationProperty.Name}Id")?.GetValue(target);

        if (foreignKey is Guid id && _foundIds.Contains(id))
        {
            return;
        }

        base.FillNavigationProperty(target, navigationProperty, modelCopy);
    }

    /// <summary>
    /// Returns a table's key mapping, from unique key to Id, or null when there is none.
    /// </summary>
    private IReadOnlyDictionary<string, Guid>? GetKeyMapping(Type table) =>
        keyMappings.GetValueOrDefault(table);

    /// <summary>
    /// Remembers a unique key that isn't in the database.
    /// </summary>
    private void RememberMissingUniqueKey(Type table, string uniqueKey)
    {
        if (!MissingUniqueKeysByReferencedTable.TryGetValue(table, out var missingUniqueKeys))
        {
            missingUniqueKeys = [];
            MissingUniqueKeysByReferencedTable[table] = missingUniqueKeys;
        }

        _ = missingUniqueKeys.Add(uniqueKey);
    }
}
