using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Service.Sleeper.Mappers.Support;

/// <summary>
/// The map context from Sleeper models to models, which fills no navigation properties, because each mapper does that
/// itself.
/// </summary>
internal sealed class SleeperMapContext : MapContext
{
    /// <inheritdoc/>
    protected override bool IsNavigationProperty(Type type) =>
        false;
}
