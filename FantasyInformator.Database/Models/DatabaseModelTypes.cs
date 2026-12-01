using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Models;

/// <summary>
/// Finds the database models of this project: the classes that derive from <see cref="BaseEntityDb"/>, named after
/// their model plus Db.
/// </summary>
internal static class DatabaseModelTypes
{
    private const string DatabaseModelSuffix = "Db";

    private static DatabaseModelLookup Lookup { get; } = new(typeof(BaseEntityDb), DatabaseModelSuffix);

    /// <summary>
    /// Returns the database model of <paramref name="modelType"/>, and throws when there is none or more than one.
    /// </summary>
    public static Type Find(Type modelType) =>
        Lookup.Find(modelType);
}
