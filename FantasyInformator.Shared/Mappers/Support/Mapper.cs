using FantasyInformator.Shared.CustomExceptions;

namespace FantasyInformator.Shared.Mappers.Support;

/// <summary>
/// Copies an object whose class is only known while the program runs, with any mapper.
/// </summary>
public interface IMapper
{
    /// <summary>
    /// Copies <paramref name="source"/> into its model or other model inside a running mapping, and throws when this
    /// mapper doesn't copy it.
    /// </summary>
    object Map(object source, MapContext context);
}

/// <summary>
/// Holds the 4 public Map methods and 4 MapWithNavigationProperties methods every pair of model and other model needs,
/// so a mapper only writes its two protected Map methods and <see cref="CreateContext"/>.
/// </summary>
public abstract class Mapper<TModel, TOtherModel> : IMapper
    where TModel : class
    where TOtherModel : class
{
    /// <summary>
    /// Copies <paramref name="otherModel"/> into a model, with a new context that fills in the navigation properties.
    /// </summary>
    public TModel Map(TOtherModel otherModel) =>
        MapWithNavigationProperties(otherModel, CreateContext());

    /// <summary>
    /// Copies <paramref name="otherModels"/> into models, sharing one new context.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TOtherModel> otherModels) =>
        MapWithNavigationProperties(otherModels, CreateContext());

    /// <summary>
    /// Copies <paramref name="model"/> into an other model, with a new context that fills in the navigation properties.
    /// </summary>
    public TOtherModel Map(TModel model) =>
        MapWithNavigationProperties(model, CreateContext());

    /// <summary>
    /// Copies <paramref name="models"/> into other models, sharing one new context.
    /// </summary>
    public IEnumerable<TOtherModel> Map(IEnumerable<TModel> models) =>
        MapWithNavigationProperties(models, CreateContext());

    /// <summary>
    /// Copies <paramref name="otherModel"/> into a model inside a running mapping, so an object met twice gets one copy.
    /// </summary>
    public TModel MapWithNavigationProperties(TOtherModel otherModel, MapContext context) =>
        context.Map(otherModel, source => Map(source, context));

    /// <summary>
    /// Copies <paramref name="otherModels"/> into models inside a running mapping.
    /// </summary>
    public IEnumerable<TModel> MapWithNavigationProperties(IEnumerable<TOtherModel> otherModels, MapContext context) =>
        [.. otherModels.Select(x => MapWithNavigationProperties(x, context))];

    /// <summary>
    /// Copies <paramref name="model"/> into an other model inside a running mapping, so an object met twice gets one
    /// copy.
    /// </summary>
    public TOtherModel MapWithNavigationProperties(TModel model, MapContext context) =>
        context.Map(model, source => Map(source, context));

    /// <summary>
    /// Copies <paramref name="models"/> into other models inside a running mapping.
    /// </summary>
    public IEnumerable<TOtherModel> MapWithNavigationProperties(IEnumerable<TModel> models, MapContext context) =>
        [.. models.Select(x => MapWithNavigationProperties(x, context))];

    /// <summary>
    /// This mapper as a <see cref="Mapper{TModel, TOtherModel}"/> with its models in the other order, copying with the
    /// same protected Map methods and context.
    /// </summary>
    public Mapper<TOtherModel, TModel> Reversed => field ??= new ReversedMapper(this);

    /// <inheritdoc/>
    object IMapper.Map(object source, MapContext context) => source switch
    {
        TOtherModel otherModel => MapWithNavigationProperties(otherModel, context),
        TModel model => MapWithNavigationProperties(model, context),
        _ => throw new MappingException(
            $"{GetType().Name} does not copy a {source.GetType().Name}.",
            source.GetType(),
            null),
    };

    /// <summary>
    /// Makes the context for a new mapping.
    /// </summary>
    protected abstract MapContext CreateContext();

    /// <summary>
    /// Copies the fields of <paramref name="source"/> into a new model, without the navigation properties, inside the
    /// running mapping <paramref name="context"/>.
    /// </summary>
    protected abstract TModel Map(TOtherModel source, MapContext context);

    /// <summary>
    /// Copies the fields of <paramref name="source"/> into a new other model, without the navigation properties,
    /// inside the running mapping <paramref name="context"/>.
    /// </summary>
    protected abstract TOtherModel Map(TModel source, MapContext context);

    /// <summary>
    /// The mapper of <see cref="Reversed"/>, which copies with the protected Map methods and context of
    /// <paramref name="mapper"/>.
    /// </summary>
    private sealed class ReversedMapper(Mapper<TModel, TOtherModel> mapper) : Mapper<TOtherModel, TModel>
    {
        protected override MapContext CreateContext() =>
            mapper.CreateContext();

        protected override TModel Map(TOtherModel source, MapContext context) =>
            mapper.Map(source, context);

        protected override TOtherModel Map(TModel source, MapContext context) =>
            mapper.Map(source, context);
    }
}
