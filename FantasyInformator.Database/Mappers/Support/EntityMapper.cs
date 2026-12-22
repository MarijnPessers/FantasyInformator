using FantasyInformator.Database.Models;
using FantasyInformator.Domain;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Database.Mappers.Support;

/// <summary>
/// A mapper between a model and its database model that maps with an <see cref="EntityMapContext"/>.
/// </summary>
internal abstract class EntityMapper<TModel, TDatabaseModel> : Mapper<TModel, TDatabaseModel>
    where TModel : BaseEntity
    where TDatabaseModel : BaseEntityDb
{
    /// <inheritdoc/>
    protected sealed override MapContext CreateContext() =>
        new EntityMapContext();

    /// <inheritdoc/>
    protected sealed override TModel Map(TDatabaseModel source, MapContext context) =>
        Map(source, (EntityMapContext)context);

    /// <inheritdoc/>
    protected sealed override TDatabaseModel Map(TModel source, MapContext context) =>
        Map(source, (EntityMapContext)context);

    /// <summary>
    /// Copies the fields of <paramref name="source"/> into a new model, without the navigation properties, inside the
    /// running mapping <paramref name="context"/>.
    /// </summary>
    protected abstract TModel Map(TDatabaseModel source, EntityMapContext context);

    /// <summary>
    /// Copies the fields of <paramref name="source"/> into a new database model, without the navigation properties,
    /// inside the running mapping <paramref name="context"/>.
    /// </summary>
    protected abstract TDatabaseModel Map(TModel source, EntityMapContext context);
}
