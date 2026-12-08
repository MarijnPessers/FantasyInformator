using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Sleeper.Mappers.Support;

/// <summary>
/// A mapper from a Sleeper model, or a tuple with Sleeper models, to a model that maps with a
/// <see cref="SleeperMapContext"/>.
/// </summary>
internal abstract class SleeperMapper<TInput, TModel> : OneWayMapper<TInput, TModel>
    where TInput : notnull
    where TModel : class
{
    /// <inheritdoc/>
    protected sealed override MapContext CreateContext() =>
        new SleeperMapContext();
}
