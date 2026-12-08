using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Nflverse.Mappers.Support;

/// <summary>
/// A mapper from an nflverse model, or a tuple with nflverse models, to a model that maps with a
/// <see cref="NflverseMapContext"/>.
/// </summary>
internal abstract class NflverseMapper<TInput, TModel> : OneWayMapper<TInput, TModel>
    where TInput : notnull
    where TModel : class
{
    /// <inheritdoc/>
    protected sealed override MapContext CreateContext() =>
        new NflverseMapContext();
}
