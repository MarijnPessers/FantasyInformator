namespace FantasyInformator.Shared.Mappers.Support;

/// <summary>
/// Holds the 4 Map methods from <typeparamref name="TInput"/> to <typeparamref name="TModel"/>, so a mapper that copies
/// only one way only writes CreateCopy and <see cref="CreateContext"/>.
/// </summary>
/// <typeparam name="TInput">What is copied: an object, or a tuple when the model needs more than one.</typeparam>
public abstract class OneWayMapper<TInput, TModel>
    where TInput : notnull
    where TModel : class
{
    /// <summary>
    /// Copies <paramref name="input"/> into a model, with a new context that fills in the links.
    /// </summary>
    public TModel Map(TInput input) =>
        Map(input, CreateContext());

    /// <summary>
    /// Copies <paramref name="input"/> into a model inside a running mapping, so an object met twice gets one copy.
    /// </summary>
    public TModel Map(TInput input, MapContext context) =>
        context.Map(input, CreateCopy);

    /// <summary>
    /// Copies <paramref name="inputs"/> into models, sharing one new context.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TInput> inputs) =>
        Map(inputs, CreateContext());

    /// <summary>
    /// Copies <paramref name="inputs"/> into models inside a running mapping.
    /// </summary>
    public IEnumerable<TModel> Map(IEnumerable<TInput> inputs, MapContext context) =>
        [.. inputs.Select(x => Map(x, context))];

    /// <summary>
    /// Makes the context for a new mapping.
    /// </summary>
    protected abstract MapContext CreateContext();

    /// <summary>
    /// Copies the fields of <paramref name="input"/> into a new model, without the links.
    /// </summary>
    protected abstract TModel CreateCopy(TInput input);
}
