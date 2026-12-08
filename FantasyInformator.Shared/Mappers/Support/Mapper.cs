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
/// Holds the 8 Map methods every pair of model and other model needs, so a mapper only writes the two CreateCopy
/// methods and <see cref="CreateContext"/>.
/// </summary>
public abstract class Mapper<TModel, TOtherModel> : IMapper
    where TModel : class
    where TOtherModel : class
{
    /// <summary>
    /// Copies <paramref name="otherModel"/> into a model, with a new context that fills in the links.
    /// </summary>
    public TModel Map(TOtherModel otherModel) =>
        Map(otherModel, CreateContext());

    /// <summary>
    /// Copies <paramref name="otherModel"/> into a model inside a running mapping, so an object met twice gets one copy.
    /// </summary>
    public TModel Map(TOtherModel otherModel, MapContext context) =>
        context.Map(otherModel, CreateCopy);

    /// <summary>
    /// Copies <paramref name="otherModels"/> into models, sharing one new context.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TOtherModel> otherModels) =>
        Map(otherModels, CreateContext());

    /// <summary>
    /// Copies <paramref name="otherModels"/> into models inside a running mapping.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TOtherModel> otherModels, MapContext context) =>
        [.. otherModels.Select(x => Map(x, context))];

    /// <summary>
    /// Copies <paramref name="model"/> into an other model, with a new context that fills in the links.
    /// </summary>
    public TOtherModel Map(TModel model) =>
        Map(model, CreateContext());

    /// <summary>
    /// Copies <paramref name="model"/> into an other model inside a running mapping, so an object met twice gets one
    /// copy.
    /// </summary>
    public TOtherModel Map(TModel model, MapContext context) =>
        context.Map(model, CreateCopy);

    /// <summary>
    /// Copies <paramref name="models"/> into other models, sharing one new context.
    /// </summary>
    public IEnumerable<TOtherModel> Map(IEnumerable<TModel> models) =>
        Map(models, CreateContext());

    /// <summary>
    /// Copies <paramref name="models"/> into other models inside a running mapping.
    /// </summary>
    public IEnumerable<TOtherModel> Map(IEnumerable<TModel> models, MapContext context) =>
        [.. models.Select(x => Map(x, context))];

    /// <summary>
    /// This mapper as a <see cref="Mapper{TModel, TOtherModel}"/> with its models in the other order, copying with the
    /// same CreateCopy methods and context.
    /// </summary>
    public Mapper<TOtherModel, TModel> Reversed => field ??= new ReversedMapper(this);

    /// <inheritdoc/>
    object IMapper.Map(object source, MapContext context) => source switch
    {
        TOtherModel otherModel => Map(otherModel, context),
        TModel model => Map(model, context),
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
    /// Copies the fields of <paramref name="source"/> into a new model, without the links.
    /// </summary>
    protected abstract TModel CreateCopy(TOtherModel source);

    /// <summary>
    /// Copies the fields of <paramref name="source"/> into a new other model, without the links.
    /// </summary>
    protected abstract TOtherModel CreateCopy(TModel source);

    /// <summary>
    /// The mapper of <see cref="Reversed"/>, which copies with the CreateCopy methods and context of
    /// <paramref name="mapper"/>.
    /// </summary>
    private sealed class ReversedMapper(Mapper<TModel, TOtherModel> mapper) : Mapper<TOtherModel, TModel>
    {
        protected override MapContext CreateContext() =>
            mapper.CreateContext();

        protected override TModel CreateCopy(TOtherModel source) =>
            mapper.CreateCopy(source);

        protected override TOtherModel CreateCopy(TModel source) =>
            mapper.CreateCopy(source);
    }
}
