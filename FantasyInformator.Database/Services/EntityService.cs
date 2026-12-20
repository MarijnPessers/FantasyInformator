using FantasyInformator.Database.Models;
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
    IDatabaseWriteService databaseWriteService,
    IDatabaseModelComparer databaseModelComparer) : IEntityService<TModel>
    where TModel : BaseEntity
    where TDatabaseModel : BaseEntityDb
{
    /// <inheritdoc/>
    public virtual async Task<IEnumerable<TModel>?> GetAllAsync(CancellationToken cancellationToken) =>
        await GetAllStoredAsync(cancellationToken) is { } databaseModels ? Map(databaseModels) : null;

    /// <inheritdoc/>
    public async Task<bool> SaveAllAsync(ImportedData<TModel> importedData, CancellationToken cancellationToken)
    {
        if (importedData.CallerName is null)
        {
            return await SaveAllAsync(importedData.Data, cancellationToken);
        }

        if (await GetAllStoredAsync(cancellationToken) is not { } existingDatabaseModels)
        {
            return false;
        }

        SetTrackingStates(importedData.Data, existingDatabaseModels);

        throw new NotImplementedException(
            $"Steps 20 to 22: save {importedData.Data.Count(model => model.State is not TrackingState.Unchanged)} "
            + $"new and changed models from {importedData.Timestamp:O}.");
    }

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

    private Task<IEnumerable<TDatabaseModel>?> GetAllStoredAsync(CancellationToken cancellationToken) =>
        databaseReadService.GetAllAsync<TDatabaseModel>(cancellationToken);

    /// <summary>
    /// Sets each of <paramref name="importedModels"/> to New, Pending or Unchanged by comparing it with the existing
    /// database model that has the same unique key; a Pending one gets that database model's Id.
    /// </summary>
    private void SetTrackingStates(
        IReadOnlyList<TModel> importedModels,
        IEnumerable<TDatabaseModel> existingDatabaseModels)
    {
        List<TDatabaseModel> importedDatabaseModels = [.. Map(importedModels)];
        var matchingDatabaseModels =
            databaseModelComparer.FindExistingDatabaseModels(importedDatabaseModels, existingDatabaseModels);

        for (var index = 0; index < importedModels.Count; index++)
        {
            var importedModel = importedModels[index];
            var existingDatabaseModel = matchingDatabaseModels[index];

            if (existingDatabaseModel is null)
            {
                importedModel.State = TrackingState.New;
                continue;
            }

            importedModel.Id = existingDatabaseModel.Id;
            importedModel.State =
                databaseModelComparer.HasSameValues(importedDatabaseModels[index], existingDatabaseModel)
                    ? TrackingState.Unchanged
                    : TrackingState.Pending;
        }
    }
}
