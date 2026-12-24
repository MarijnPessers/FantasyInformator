using System.Reflection;
using FantasyInformator.Shared.Extensions;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The caller names of all API calls, limited or not.
/// </summary>
public interface IApiCallerNames
{
    /// <summary>
    /// Returns the caller name of every public method that returns imported data.
    /// </summary>
    IReadOnlyList<string> FindAllCallerNames();
}

/// <summary>
/// The caller names of all API calls, limited or not.
/// </summary>
public class ApiCallerNames : IApiCallerNames
{
    private const string AssemblyNamePrefix = "FantasyInformator";

    /// <inheritdoc/>
    public IReadOnlyList<string> FindAllCallerNames() =>
        [.. FindServiceTypes().SelectMany(FindCallerNames).Distinct()];

    /// <summary>
    /// Returns every class of the application that can be instantiated.
    /// </summary>
    private static IEnumerable<Type> FindServiceTypes() =>
        AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name?.StartsWith(AssemblyNamePrefix, StringComparison.Ordinal) == true)
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false });

    /// <summary>
    /// Returns the caller name of each public method of one class that returns imported data.
    /// </summary>
    private static IEnumerable<string> FindCallerNames(Type serviceType) =>
        serviceType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
            .Where(ReturnsImportedData)
            .Select(method => serviceType.CreateCallerName(method.Name));

    /// <summary>
    /// Returns whether a method returns imported data in a task.
    /// </summary>
    private static bool ReturnsImportedData(MethodInfo method) =>
        method.ReturnType.GenericTypeArguments is [{ IsGenericType: true } dataType]
        && dataType.GetGenericTypeDefinition() == typeof(ImportedData<>);
}
