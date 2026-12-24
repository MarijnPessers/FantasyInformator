using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Text;
using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models;
using FantasyInformator.Database.Resources;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.Database.Helpers;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FantasyInformator.Database.Services;

/// <summary>
/// Compares database models by the columns of their table.
/// </summary>
internal interface IDatabaseModelComparer
{
    /// <summary>
    /// Returns a lookup list of <paramref name="existingDatabaseModels"/>, each under its unique key.
    /// </summary>
    Dictionary<string, TDatabaseModel> CreateExistingDatabaseModelLookup<TDatabaseModel>(
        IEnumerable<TDatabaseModel> existingDatabaseModels)
        where TDatabaseModel : BaseEntityDb;

    /// <summary>
    /// Returns the existing database model with the same unique key as <paramref name="databaseModel"/>.
    /// </summary>
    TDatabaseModel? FindMatchingDatabaseModel<TDatabaseModel>(
        TDatabaseModel databaseModel,
        Dictionary<string, TDatabaseModel> existingDatabaseModelsByUniqueKey)
        where TDatabaseModel : BaseEntityDb;

    /// <summary>
    /// Returns whether both have the same value in every column except the primary key and the columns with
    /// <c>[CompareOnImport(false)]</c>.
    /// </summary>
    bool HasSameValues<TDatabaseModel>(TDatabaseModel databaseModel, TDatabaseModel otherDatabaseModel)
        where TDatabaseModel : BaseEntityDb;

    /// <summary>
    /// Pins an Error notice and returns false when a referenced unique key is missing from the database.
    /// </summary>
    bool ValidateForeignKeys<TDatabaseModel>(
        IEnumerable<TDatabaseModel> databaseModels,
        IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings)
        where TDatabaseModel : BaseEntityDb;
}

/// <summary>
/// Compares database models by the columns EF knows for their table.
/// </summary>
internal sealed class DatabaseModelComparer(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    INoticeBoard noticeBoard) : IDatabaseModelComparer
{
    private static readonly CompositeFormat ForeignKeysMissingFormat =
        CompositeFormat.Parse(Texts.ForeignKeysMissingMessage);

    private readonly Lazy<IModel> _model = new(() =>
    {
        using var context = contextFactory.CreateDbContext();

        return context.Model;
    });

    /// <summary>
    /// The compared properties per database model class, so they're looked up once.
    /// </summary>
    private readonly ConcurrentDictionary<Type, List<PropertyInfo>> _comparedPropertiesByType = new();

    /// <summary>
    /// The unique key properties per database model class, so they're looked up once.
    /// </summary>
    private readonly ConcurrentDictionary<Type, List<PropertyInfo>> _uniqueKeyPropertiesByType = new();

    /// <inheritdoc/>
    public Dictionary<string, TDatabaseModel> CreateExistingDatabaseModelLookup<TDatabaseModel>(
        IEnumerable<TDatabaseModel> existingDatabaseModels)
        where TDatabaseModel : BaseEntityDb
    {
        var uniqueKeyProperties = FindUniqueKeyProperties(typeof(TDatabaseModel));

        return existingDatabaseModels.ToDictionary(
            existingDatabaseModel => GetUniqueKey(existingDatabaseModel, uniqueKeyProperties));
    }

    /// <inheritdoc/>
    public TDatabaseModel? FindMatchingDatabaseModel<TDatabaseModel>(
        TDatabaseModel databaseModel,
        Dictionary<string, TDatabaseModel> existingDatabaseModelsByUniqueKey)
        where TDatabaseModel : BaseEntityDb =>
        existingDatabaseModelsByUniqueKey.GetValueOrDefault(
            GetUniqueKey(databaseModel, FindUniqueKeyProperties(typeof(TDatabaseModel))));

    /// <inheritdoc/>
    public bool HasSameValues<TDatabaseModel>(TDatabaseModel databaseModel, TDatabaseModel otherDatabaseModel)
        where TDatabaseModel : BaseEntityDb =>
        FindComparedProperties(typeof(TDatabaseModel))
            .TrueForAll(property => Equals(property.GetValue(databaseModel), property.GetValue(otherDatabaseModel)));

    /// <inheritdoc/>
    public bool ValidateForeignKeys<TDatabaseModel>(
        IEnumerable<TDatabaseModel> databaseModels,
        IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings)
        where TDatabaseModel : BaseEntityDb
    {
        var missingUniqueKeysByReferencedTable = GetMissingUniqueKeysByReferencedTable(databaseModels, keyMappings);

        if (missingUniqueKeysByReferencedTable.Count == 0)
        {
            return true;
        }

        var missingUniqueKeys = string.Join(
            "; ",
            missingUniqueKeysByReferencedTable.Select(pair => $"{pair.Key.Name}: {string.Join(", ", pair.Value)}"));

        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.ForeignKeysMissingHeader,
            string.Format(CultureInfo.CurrentCulture, ForeignKeysMissingFormat, missingUniqueKeys),
            ShowToUser: true,
            null));

        return false;
    }

    /// <summary>
    /// Returns the properties that make up the unique key of <paramref name="databaseModelType"/>.
    /// </summary>
    private List<PropertyInfo> FindUniqueKeyProperties(Type databaseModelType) =>
        _uniqueKeyPropertiesByType.GetOrAdd(
            databaseModelType,
            type =>
            [
                .. FindEntityType(type)
                    .GetIndexes()
                    .Single(index => index.IsUnique)
                    .Properties
                    .Select(property => property.PropertyInfo!),
            ]);

    /// <summary>
    /// Returns the unique key of <paramref name="databaseModel"/> as one text. Concats if multiple pieces exist.
    /// </summary>
    private static string GetUniqueKey(object databaseModel, List<PropertyInfo> uniqueKeyProperties) =>
        UniqueKeyHelper.ConcatenateFields(uniqueKeyProperties.Select(property => property.GetValue(databaseModel)));

    /// <summary>
    /// Returns the properties of <paramref name="databaseModelType"/> that are compared when importing.
    /// </summary>
    private List<PropertyInfo> FindComparedProperties(Type databaseModelType) =>
        _comparedPropertiesByType.GetOrAdd(
            databaseModelType,
            type =>
            [
                .. FindEntityType(type)
                    .GetProperties()
                    .Where(ShouldCompareColumn)
                    .Select(property => property.PropertyInfo!),
            ]);

    /// <summary>
    /// Returns the referenced unique keys that are missing from the database.
    /// </summary>
    private Dictionary<Type, List<string>> GetMissingUniqueKeysByReferencedTable<TDatabaseModel>(
        IEnumerable<TDatabaseModel> databaseModels,
        IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings)
        where TDatabaseModel : BaseEntityDb
    {
        Dictionary<Type, List<string>> missingUniqueKeysByReferencedTable = [];
        var navigationProperties = FindEntityType(typeof(TDatabaseModel))
            .GetNavigations()
            .Where(navigation => navigation.IsOnDependent && !navigation.IsCollection);

        foreach (var navigationProperty in navigationProperties)
        {
            var referencedTable = navigationProperty.TargetEntityType.ClrType;
            var uniqueKeyProperties = FindUniqueKeyProperties(referencedTable);
            List<string> missingUniqueKeys =
            [
                .. databaseModels
                    .Select(databaseModel => navigationProperty.PropertyInfo!.GetValue(databaseModel))
                    .OfType<object>()
                    .Select(referencedDatabaseModel => GetUniqueKey(referencedDatabaseModel, uniqueKeyProperties))
                    .Where(uniqueKey => !keyMappings[referencedTable].ContainsKey(uniqueKey))
                    .Distinct(),
            ];

            if (missingUniqueKeys.Count > 0)
            {
                missingUniqueKeysByReferencedTable[referencedTable] =
                [
                    .. missingUniqueKeysByReferencedTable.GetValueOrDefault(referencedTable, [])
                        .Union(missingUniqueKeys),
                ];
            }
        }

        return missingUniqueKeysByReferencedTable;
    }

    private IEntityType FindEntityType(Type databaseModelType) =>
        _model.Value.FindEntityType(databaseModelType)
            ?? throw new InvalidOperationException(
                $"{databaseModelType.Name} is not a table of {nameof(FantasyInformatorDbContext)}.");

    /// <summary>
    /// Returns whether <paramref name="property"/> is compared when importing.
    /// </summary>
    private static bool ShouldCompareColumn(IProperty property) =>
        property.PropertyInfo is { } propertyInfo
        && !property.IsPrimaryKey()
        && propertyInfo.GetCustomAttribute<CompareOnImportAttribute>()?.CompareOnImport is not false;
}
