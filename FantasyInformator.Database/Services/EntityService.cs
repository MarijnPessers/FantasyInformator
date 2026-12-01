using FantasyInformator.Domain;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services;

/// <summary>
/// The database service for one class of models.
/// </summary>
public interface IEntityService<TModel>
    where TModel : BaseEntity
{
    /// <summary>
    /// Gets every <typeparamref name="TModel"/>, with its links to other models left null.
    /// </summary>
    Task<IEnumerable<TModel>> GetAll(CancellationToken cancellationToken);
}

/// <summary>
/// The database service for one class of models, with a <see cref="GetAll"/> that a derived class may override.
/// </summary>
internal abstract class EntityService<TModel>(IDatabaseReadService databaseReadService) : IEntityService<TModel>
    where TModel : BaseEntity
{
    /// <inheritdoc/>
    public virtual Task<IEnumerable<TModel>> GetAll(CancellationToken cancellationToken) =>
        databaseReadService.ReadAll<TModel>(cancellationToken);
}
