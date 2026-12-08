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
}
