using FantasyInformator.Database.Models;
using FantasyInformator.Domain;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Database.Mappers.Support;

/// <summary>
/// The map context between a model and its database model, where a property that holds a model or database model is a
/// link, and every copy gets the base fields of its original.
/// </summary>
internal sealed class EntityMapContext : MapContext
{
    /// <inheritdoc/>
    protected override bool IsLink(Type type) =>
        typeof(BaseEntity).IsAssignableFrom(type) || typeof(BaseEntityDb).IsAssignableFrom(type);

    /// <inheritdoc/>
    protected override void OnCopied(object source, object target)
    {
        if (source is BaseEntityDb sourceDatabaseModel && target is BaseEntity targetModel)
        {
            _ = targetModel.MapBase(sourceDatabaseModel);
        }
        else if (source is BaseEntity sourceModel && target is BaseEntityDb targetDatabaseModel)
        {
            _ = targetDatabaseModel.MapBase(sourceModel);
        }
        else
        {
            // Any other pair gets only its own fields.
        }
    }
}
