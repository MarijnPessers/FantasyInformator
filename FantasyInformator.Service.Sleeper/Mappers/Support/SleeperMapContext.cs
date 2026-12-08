using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Sleeper.Mappers.Support;

/// <summary>
/// The map context from Sleeper models to models, where no property is a link, because each mapper makes the stubs it
/// links to itself.
/// </summary>
internal sealed class SleeperMapContext : MapContext
{
    /// <inheritdoc/>
    protected override bool IsLink(Type type) =>
        false;
}
