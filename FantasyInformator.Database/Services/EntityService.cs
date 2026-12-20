using FantasyInformator.Domain;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Database.Services;

/// <summary>
/// The database service for one class of models.
/// </summary>
public interface IEntityService<TModel>
    where TModel : BaseEntity
{
    /// <summary>
    /// Gets every <typeparamref name="TModel"/>, with its links to other models left null, or <see langword="null"/> when
    /// the read fails.
    /// </summary>
    Task<IEnumerable<TModel>?> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Saves the imported models and, with a caller name, its last-call time; returns false with a notice when that fails.
    /// </summary>
    Task<bool> SaveAllAsync(ImportedData<TModel> importedData, CancellationToken cancellationToken);

    /// <summary>
    /// Saves <paramref name="models"/> in one transaction by their tracking state: New is added, Pending updated, Deleted
    /// removed and Unchanged skipped. Returns false when the save fails.
    /// </summary>
    Task<bool> SaveAllAsync(IEnumerable<TModel> models, CancellationToken cancellationToken);
}

/// <summary>
/// The database service for one class of models and its database model, with a <see cref="GetAllAsync"/> that a
/// derived class may override.
/// </summary>
internal abstract class EntityService<TModel, TDatabaseModel>(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService) : IEntityService<TModel>
    where TModel : BaseEntity
    where TDatabaseModel : class
{
    /// <inheritdoc/>
    public virtual async Task<IEnumerable<TModel>?> GetAllAsync(CancellationToken cancellationToken) =>
        await databaseReadService.GetAllAsync<TDatabaseModel>(cancellationToken) is { } databaseModels
            ? Map(databaseModels)
            : null;

    /// <inheritdoc/>
    public Task<bool> SaveAllAsync(ImportedData<TModel> importedData, CancellationToken cancellationToken) =>
        importedData.CallerName is null
            ? SaveAllAsync(importedData.Data, cancellationToken)
            : throw new NotImplementedException(
                $"Steps 18 to 22: save {importedData.Data.Count} models from {importedData.Timestamp:O}.");

    /// <inheritdoc/>
    public Task<bool> SaveAllAsync(IEnumerable<TModel> models, CancellationToken cancellationToken)
    {
        List<TDatabaseModel> databaseModelsToAdd =
            [.. Map(models.Where(model => model.State is TrackingState.New))];
        List<TDatabaseModel> databaseModelsToUpdate =
            [.. Map(models.Where(model => model.State is TrackingState.Pending))];
        List<TDatabaseModel> databaseModelsToDelete =
            [.. Map(models.Where(model => model.State is TrackingState.Deleted))];

        return databaseWriteService.SaveAllAsync(
            databaseModelsToAdd,
            databaseModelsToUpdate,
            databaseModelsToDelete,
            cancellationToken);
    }

    /// <summary>
    /// Returns the models copied from <paramref name="databaseModels"/>.
    /// </summary>
    protected abstract IEnumerable<TModel> Map(IEnumerable<TDatabaseModel> databaseModels);

    /// <summary>
    /// Returns the database models copied from <paramref name="models"/>, in the same order.
    /// </summary>
    protected abstract IEnumerable<TDatabaseModel> Map(IEnumerable<TModel> models);
}
