using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Mappers.Support;

/// <summary>
/// Copies a model with its navigation properties within one mapping, and gives an original that comes up again its
/// first copy, so a navigation property that refers back doesn't loop forever.
/// </summary>
public abstract class MapContext
{
    /// <summary>
    /// The navigation properties of each pair of original and copy, per context class, so they're found only once.
    /// </summary>
    private static readonly
        ConcurrentDictionary<(Type Context, Type Source, Type Target), IReadOnlyList<NavigationProperty>>
        NavigationProperties = new();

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
    /// Copies <paramref name="source"/> with all its navigation properties, or returns its copy when this mapping
    /// already copied it.
    /// </summary>
    /// <param name="create">Makes the copy of the original, without its navigation properties.</param>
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

        // Keeps the copy before its navigation properties are filled, so one that refers to this original finds it.
        _mapped[source] = target;

        // Takes the navigation properties from the field NavigationProperties, and finds them on first use.
        foreach (var navigationProperty in NavigationProperties.GetOrAdd(
            (GetType(), typeof(TSource), typeof(TTarget)),
            key => FindNavigationProperties(key.Source, key.Target)))
        {
            navigationProperty.Fill(source, target, this);
        }

        return target;
    }

    /// <summary>
    /// Returns true when a property that holds <paramref name="type"/>, or a list of it, is a navigation property
    /// copied with its own mapper.
    /// </summary>
    protected abstract bool IsNavigationProperty(Type type);

    /// <summary>
    /// Runs right after a copy is made, before its navigation properties are filled, to set what every copy gets
    /// besides its own fields.
    /// </summary>
    protected virtual void OnCopied(object source, object target)
    {
        // By default every copy only gets its own fields.
    }

    /// <summary>
    /// Puts a copied model in its navigation property.
    /// </summary>
    protected virtual void FillNavigationProperty(object target, PropertyInfo navigationProperty, object modelCopy) =>
        navigationProperty.SetValue(target, modelCopy);

    /// <summary>
    /// Returns the navigation properties of <paramref name="targetType"/>, each with the mapper that copies it, and
    /// throws when <paramref name="sourceType"/> has no property with the name of one.
    /// </summary>
    private List<NavigationProperty> FindNavigationProperties(Type sourceType, Type targetType)
    {
        var navigationProperties = new List<NavigationProperty>();

        foreach (var targetProperty in targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var isList = IsList(targetProperty.PropertyType);
            var targetNavigationType = isList
                ? targetProperty.PropertyType.GetGenericArguments()[0]
                : targetProperty.PropertyType;

            if (!IsNavigationProperty(targetNavigationType))
            {
                continue;
            }

            var sourceProperty = sourceType.GetProperty(targetProperty.Name)
                ?? throw new MappingException(
                    $"{sourceType.Name} has no property {targetProperty.Name} to map into {targetType.Name}.",
                    sourceType,
                    targetType,
                    targetProperty.Name);
            var sourceNavigationType = isList
                ? sourceProperty.PropertyType.GetGenericArguments()[0]
                : sourceProperty.PropertyType;

            var mapper = FindMethodInfo
                .MakeGenericMethod(sourceNavigationType, targetNavigationType)
                .CreateDelegate<Func<Assembly, IMapper>>()(GetType().Assembly);
            navigationProperties.Add(new NavigationProperty(sourceProperty, targetProperty, mapper, isList));
        }

        return navigationProperties;
    }

    private static bool IsList(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);

    /// <summary>
    /// A property that holds a model or a list of models, with the mapper that copies them from original to copy.
    /// </summary>
    private sealed record NavigationProperty(PropertyInfo Source, PropertyInfo Target, IMapper Mapper, bool HoldsList)
    {
        /// <summary>
        /// Fills this navigation property of <paramref name="target"/> from the same one of <paramref name="source"/>,
        /// and leaves it null when that one is null.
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
                context.FillNavigationProperty(target, Target, Mapper.Map(value, context));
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
