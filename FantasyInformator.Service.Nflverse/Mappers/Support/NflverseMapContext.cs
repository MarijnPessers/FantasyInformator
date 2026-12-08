using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Nflverse.Mappers.Support;

/// <summary>
/// The map context from nflverse models to models, where no property is a link, because each mapper makes the stubs it
/// links to itself.
/// </summary>
internal sealed class NflverseMapContext : MapContext
{
    /// <inheritdoc/>
    protected override bool IsLink(Type type) =>
        false;
}
