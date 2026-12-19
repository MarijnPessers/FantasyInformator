using System.Reflection;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.Extensions;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The caller names of all methods with <see cref="LimitedCallAttribute"/>, so also the names the files of waiting
/// limited-call data can have, without <c>.json</c>. It searches the loaded assemblies whose name starts with
/// <c>FantasyInformator</c> on the first request and keeps the result in memory.
/// </summary>
public class LimitedCallerNames
{
    private const string AssemblyNamePrefix = "FantasyInformator";

    private readonly Lazy<IReadOnlyList<string>> _callerNames = new(FindAllCallerNames);

    /// <summary>
    /// The caller name of each public method with <see cref="LimitedCallAttribute"/> in a class that derives from
    /// <see cref="LimitedCallService"/>.
    /// </summary>
    public IReadOnlyList<string> CallerNames => _callerNames.Value;

    private static IReadOnlyList<string> FindAllCallerNames() =>
    [
        .. AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name?.StartsWith(AssemblyNamePrefix, StringComparison.Ordinal) == true)
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(LimitedCallService)))
            .SelectMany(type => type
                .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
                .Where(method => method.IsDefined(typeof(LimitedCallAttribute), inherit: false))
                .Select(method => type.CreateCallerName(method.Name))),
    ];
}
