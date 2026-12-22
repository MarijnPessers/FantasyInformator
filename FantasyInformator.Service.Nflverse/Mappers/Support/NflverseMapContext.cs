using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Nflverse.Mappers.Support;

/// <summary>
/// The map context from nflverse models to models, which fills no navigation properties, because each mapper does that
/// itself.
/// </summary>
internal sealed class NflverseMapContext : MapContext
{
    /// <inheritdoc/>
    protected override bool IsNavigationProperty(Type type) =>
        false;
}
