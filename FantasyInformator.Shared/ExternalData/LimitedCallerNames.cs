using System.Reflection;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.Extensions;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The caller names of all methods with <see cref="LimitedCallAttribute"/>, so also the names the files of waiting
/// limited-call data can have, without <c>.json</c>, each with its attribute. It searches the loaded assemblies whose
/// name starts with <c>FantasyInformator</c> on the first request and keeps the result in memory.
/// </summary>
public class LimitedCallerNames
{
    private const string AssemblyNamePrefix = "FantasyInformator";

    private readonly Lazy<IReadOnlyDictionary<string, LimitedCallAttribute>> _limitedCallsByCallerName =
        new(FindAllLimitedCalls);

    private readonly Lazy<IReadOnlyList<string>> _callerNames;

    public LimitedCallerNames() =>
        _callerNames = new Lazy<IReadOnlyList<string>>(() => [.. _limitedCallsByCallerName.Value.Keys]);

    /// <summary>
    /// The caller name of each public method with <see cref="LimitedCallAttribute"/> in a class that derives from
    /// <see cref="LimitedCallService"/>.
    /// </summary>
    public IReadOnlyList<string> CallerNames => _callerNames.Value;

    /// <summary>
    /// Returns the attribute of the limited call with this caller name, or null when there is no such call.
    /// </summary>
    public LimitedCallAttribute? FindLimitedCall(string callerName) =>
        _limitedCallsByCallerName.Value.GetValueOrDefault(callerName);

    /// <summary>
    /// Returns the attribute of each limited call by its caller name.
    /// </summary>
    private static IReadOnlyDictionary<string, LimitedCallAttribute> FindAllLimitedCalls() =>
        AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name?.StartsWith(AssemblyNamePrefix, StringComparison.Ordinal) == true)
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(LimitedCallService)))
            .SelectMany(FindLimitedCalls)
            .DistinctBy(limitedCallByCallerName => limitedCallByCallerName.Key)
            .ToDictionary();

    /// <summary>
    /// Returns the attribute of each limited call of one service by its caller name.
    /// </summary>
    private static IEnumerable<KeyValuePair<string, LimitedCallAttribute>> FindLimitedCalls(Type serviceType) =>
        from method in serviceType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
        let limitedCallAttribute = method.GetCustomAttribute<LimitedCallAttribute>(inherit: false)
        where limitedCallAttribute is not null
        select KeyValuePair.Create(serviceType.CreateCallerName(method.Name), limitedCallAttribute);
}
