namespace FantasyInformator.Shared.Database;

/// <summary>
/// Finds the database model of a model among the classes in the project of <paramref name="databaseModelBaseType"/>
/// that derive from it, by the name of the model plus <paramref name="databaseModelSuffix"/>.
/// </summary>
public sealed class DatabaseModelLookup(Type databaseModelBaseType, string databaseModelSuffix)
{
    /// <summary>
    /// Every database model in the project of the base class, picked out once, so <see cref="Find"/> doesn't search
    /// the project each time.
    /// </summary>
    private readonly Type[] _databaseModels =
    [
        .. databaseModelBaseType.Assembly.GetTypes()
            .Where(x => x is { IsClass: true, IsAbstract: false } && x.IsAssignableTo(databaseModelBaseType)),
    ];

    /// <summary>
    /// Returns the database model of <paramref name="modelType"/>, and throws when there is none or more than one.
    /// </summary>
    public Type Find(Type modelType) =>
        _databaseModels.Single(x => x.Name == modelType.Name + databaseModelSuffix);
}
