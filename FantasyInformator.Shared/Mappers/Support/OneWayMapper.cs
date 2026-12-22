namespace FantasyInformator.Shared.Mappers.Support;

/// <summary>
/// Holds the 2 public Map methods and 2 MapWithNavigationProperties methods from <typeparamref name="TInput"/> to
/// <typeparamref name="TModel"/>, so a mapper that copies only one way only writes its protected Map method and
/// <see cref="CreateContext"/>.
/// </summary>
/// <typeparam name="TInput">What is copied: an object, or a tuple when the model needs more than one.</typeparam>
public abstract class OneWayMapper<TInput, TModel>
    where TInput : notnull
    where TModel : class
{
    /// <summary>
    /// Copies <paramref name="input"/> into a model, with a new context that fills in the navigation properties.
    /// </summary>
    public TModel Map(TInput input) =>
        MapWithNavigationProperties(input, CreateContext());

    /// <summary>
    /// Copies <paramref name="inputs"/> into models, sharing one new context.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TInput> inputs) =>
        MapWithNavigationProperties(inputs, CreateContext());

    /// <summary>
    /// Copies <paramref name="input"/> into a model inside a running mapping, so an object met twice gets one copy.
    /// </summary>
    public TModel MapWithNavigationProperties(TInput input, MapContext context) =>
        context.Map(input, source => Map(source, context));

    /// <summary>
    /// Copies <paramref name="inputs"/> into models inside a running mapping.
    /// </summary>
    public IEnumerable<TModel> MapWithNavigationProperties(IEnumerable<TInput> inputs, MapContext context) =>
        [.. inputs.Select(x => MapWithNavigationProperties(x, context))];

    /// <summary>
    /// Makes the context for a new mapping.
    /// </summary>
    protected abstract MapContext CreateContext();

    /// <summary>
    /// Copies the fields of <paramref name="input"/> into a new model, without the navigation properties, inside the
    /// running mapping <paramref name="context"/>.
    /// </summary>
    protected abstract TModel Map(TInput input, MapContext context);
}
