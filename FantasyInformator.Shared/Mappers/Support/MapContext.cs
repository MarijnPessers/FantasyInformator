using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Mappers.Support;

/// <summary>
/// Copies a model with its links within one mapping, and gives an original that comes up again its first copy, so links
/// back don't loop forever.
/// </summary>
public abstract class MapContext
{
    /// <summary>
    /// The links of each pair of original and copy, per context class, so each pair's links are found only once.
    /// </summary>
    private static readonly ConcurrentDictionary<(Type Context, Type Source, Type Target), IReadOnlyList<Link>> Links =
        new();

    /// <summary>
    /// Read as Find + MethodInfo: data about the method <see cref="MapperLookup.Find{TModel, TOtherModel}"/>.
    /// </summary>
    private static readonly MethodInfo FindMethodInfo =
        typeof(MapperLookup).GetMethod(nameof(MapperLookup.Find), 2, [typeof(Assembly)])!;

    /// <summary>
    /// Each original this mapping copied, with its copy; an original is found only as the same object, not by equal
    /// values.
    /// </summary>
    private readonly Dictionary<object, object> _mapped = [with(ReferenceEqualityComparer.Instance)];

    /// <summary>
    /// Copies <paramref name="source"/> with all its links, or returns its copy when this mapping already copied it.
    /// </summary>
    /// <param name="create">Makes the copy of the original, without its links.</param>
    public TTarget Map<TSource, TTarget>(TSource source, Func<TSource, TTarget> create)
        where TSource : notnull
        where TTarget : class
    {
        if (_mapped.TryGetValue(source, out var known))
        {
            return (TTarget)known;
        }

        var target = create(source);
        OnCopied(source, target);

        // Keeps the copy before its links are filled, so a link back to this original finds it.
        _mapped[source] = target;

        // Takes the links of TSource and TTarget from the field Links, and finds them on first use.
        foreach (var link in Links.GetOrAdd(
            (GetType(), typeof(TSource), typeof(TTarget)),
            key => FindLinks(key.Source, key.Target)))
        {
            link.Fill(source, target, this);
        }

        return target;
    }

    /// <summary>
    /// Returns true when a property that holds <paramref name="type"/>, or a list of it, is a link copied with its own
    /// mapper.
    /// </summary>
    protected abstract bool IsLink(Type type);

    /// <summary>
    /// Runs right after a copy is made, before its links are filled, to set what every copy gets besides its own fields.
    /// </summary>
    protected virtual void OnCopied(object source, object target)
    {
        // By default every copy only gets its own fields.
    }

    /// <summary>
    /// Returns the links of <paramref name="targetType"/>, each with the mapper that copies it, and throws when
    /// <paramref name="sourceType"/> has no property with the name of a link.
    /// </summary>
    private List<Link> FindLinks(Type sourceType, Type targetType)
    {
        var links = new List<Link>();

        foreach (var targetProperty in targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var isList = IsList(targetProperty.PropertyType);
            var targetLinkType = isList ? targetProperty.PropertyType.GetGenericArguments()[0] : targetProperty.PropertyType;

            if (!IsLink(targetLinkType))
            {
                continue;
            }

            var sourceProperty = sourceType.GetProperty(targetProperty.Name)
                ?? throw new MappingException(
                    $"{sourceType.Name} has no property {targetProperty.Name} to map into {targetType.Name}.",
                    sourceType,
                    targetType,
                    targetProperty.Name);
            var sourceLinkType = isList ? sourceProperty.PropertyType.GetGenericArguments()[0] : sourceProperty.PropertyType;

            var mapper = FindMethodInfo
                .MakeGenericMethod(sourceLinkType, targetLinkType)
                .CreateDelegate<Func<Assembly, IMapper>>()(GetType().Assembly);
            links.Add(new Link(sourceProperty, targetProperty, mapper, isList));
        }

        return links;
    }

    private static bool IsList(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);

    /// <summary>
    /// One link of a pair: the property of the original, the property of the copy, the mapper that copies what it
    /// holds, and whether it holds a list.
    /// </summary>
    private sealed record Link(PropertyInfo Source, PropertyInfo Target, IMapper Mapper, bool HoldsList)
    {
        /// <summary>
        /// Fills this link of <paramref name="target"/> from the same link of <paramref name="source"/>, and leaves it
        /// null when that one is null.
        /// </summary>
        public void Fill(object source, object target, MapContext context)
        {
            var value = Source.GetValue(source);

            if (value is null)
            {
                return;
            }

            if (!HoldsList)
            {
                Target.SetValue(target, Mapper.Map(value, context));
                return;
            }

            var items = (IList)Activator.CreateInstance(Target.PropertyType)!;
            Target.SetValue(target, items);

            foreach (var item in (IList)value)
            {
                _ = items.Add(Mapper.Map(item, context));
            }
        }
    }
}
