using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models;
using FantasyInformator.Shared.Database;

namespace FantasyInformator.Database.Services;

/// <summary>
/// The database service for imported data.
/// </summary>
internal interface IImportedDataService
{
    /// <summary>
    /// Saves the new and changed imported data with its last-call time, and returns false when that fails.
    /// </summary>
    /// <param name="mapImportedModels">Maps the imported models to database models.</param>
    /// <param name="callerName">The caller name of the call that gave the imported data.</param>
    /// <param name="leagueInstanceExternalId">Empty when the league id isn't part of the call.</param>
    /// <param name="calledAtUtc">The last-call time to save.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    Task<bool> SaveAllAsync<TDatabaseModel>(
        Func<EntityMapContext, IEnumerable<TDatabaseModel>> mapImportedModels,
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
        where TDatabaseModel : BaseEntityDb;
}

/// <summary>
/// Finds out which imported data is new or changed, and saves it.
/// </summary>
internal class ImportedDataService(
    IDatabaseReadService databaseReadService,
    IDatabaseModelComparer databaseModelComparer,
    IImportedDataWriteService importedDataWriteService) : IImportedDataService
{
    /// <inheritdoc/>
    public async Task<bool> SaveAllAsync<TDatabaseModel>(
        Func<EntityMapContext, IEnumerable<TDatabaseModel>> mapImportedModels,
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
        where TDatabaseModel : BaseEntityDb
    {
        if (await databaseReadService.GetAllAsync<TDatabaseModel>(cancellationToken) is not { } existingDatabaseModels
            || await CreateImportedDatabaseModelsAsync(mapImportedModels, cancellationToken)
                is not { } importedDatabaseModels)
        {
            return false;
        }

        DefineImportedDataToSave(
            importedDatabaseModels,
            existingDatabaseModels,
            out var databaseModelsToAdd,
            out var databaseModelsToUpdate);

        return await importedDataWriteService.SaveAllAsync(
            databaseModelsToAdd,
            databaseModelsToUpdate,
            callerName,
            leagueInstanceExternalId,
            calledAtUtc,
            cancellationToken);
    }

    /// <summary>
    /// Maps the imported models to database models, or returns null when that fails.
    /// </summary>
    private async Task<List<TDatabaseModel>?> CreateImportedDatabaseModelsAsync<TDatabaseModel>(
        Func<EntityMapContext, IEnumerable<TDatabaseModel>> mapImportedModels,
        CancellationToken cancellationToken)
        where TDatabaseModel : BaseEntityDb
    {
        var keyMappings = await databaseReadService.GetKeyMappingsAsync<TDatabaseModel>(cancellationToken);

        if (keyMappings is null)
        {
            return null;
        }

        List<TDatabaseModel> importedDatabaseModels = [.. mapImportedModels(new EntityMapContext(keyMappings))];

        return databaseModelComparer.ValidateForeignKeys(importedDatabaseModels, keyMappings)
            ? importedDatabaseModels
            : null;
    }

    /// <summary>
    /// Gives the new imported database models to add and the changed ones to update; unchanged ones are left out.
    /// </summary>
    private void DefineImportedDataToSave<TDatabaseModel>(
        List<TDatabaseModel> importedDatabaseModels,
        IEnumerable<TDatabaseModel> existingDatabaseModels,
        out List<TDatabaseModel> databaseModelsToAdd,
        out List<TDatabaseModel> databaseModelsToUpdate)
        where TDatabaseModel : BaseEntityDb
    {
        var existingDatabaseModelsByUniqueKey =
            databaseModelComparer.CreateExistingDatabaseModelLookup(existingDatabaseModels);
        databaseModelsToAdd = [];
        databaseModelsToUpdate = [];

        foreach (var importedDatabaseModel in importedDatabaseModels)
        {
            var existingDatabaseModel = databaseModelComparer.FindMatchingDatabaseModel(
                importedDatabaseModel,
                existingDatabaseModelsByUniqueKey);

            if (existingDatabaseModel is null)
            {
                databaseModelsToAdd.Add(importedDatabaseModel);
            }
            else if (!databaseModelComparer.HasSameValues(importedDatabaseModel, existingDatabaseModel))
            {
                importedDatabaseModel.Id = existingDatabaseModel.Id;
                databaseModelsToUpdate.Add(importedDatabaseModel);
            }
            else
            {
                // A database model with the same values as the stored one isn't saved.
            }
        }
    }
}
