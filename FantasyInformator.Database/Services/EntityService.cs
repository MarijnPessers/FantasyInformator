using System.Globalization;
using System.Text;
using System.Transactions;
using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models;
using FantasyInformator.Database.Resources;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Domain;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Database.Services;

/// <summary>
/// The database service for one class of models.
/// </summary>
public interface IEntityService<TModel>
    where TModel : BaseEntity
{
    /// <summary>
    /// Gets every <typeparamref name="TModel"/>, with its navigation properties left null, or <see langword="null"/>
    /// when the read fails.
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
    IDatabaseModelComparer databaseModelComparer,
    ILastApiCallService lastApiCallService,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard) : IEntityService<TModel>
    where TModel : BaseEntity
    where TDatabaseModel : BaseEntityDb
{
    private static readonly CompositeFormat ForeignKeysMissingFormat =
        CompositeFormat.Parse(Texts.ForeignKeysMissingMessage);

    private static readonly CompositeFormat ImportNotSavedFormat =
        CompositeFormat.Parse(Texts.ImportNotSavedMessage);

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

        if (await GetAllStoredAsync(cancellationToken) is not { } existingDatabaseModels
            || await CreateImportedDatabaseModelsAsync(importedData.Data, cancellationToken)
                is not { } importedDatabaseModels)
        {
            return false;
        }

        DefineimportedDataToSave(
            importedDatabaseModels,
            existingDatabaseModels,
            out var databaseModelsToAdd,
            out var databaseModelsToUpdate);

        return await SaveInTransactionAsync(
            databaseModelsToAdd,
            databaseModelsToUpdate,
            importedData.CallerName,
            importedData.Timestamp,
            cancellationToken);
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

    /// <summary>
    /// Returns the database models copied from <paramref name="models"/>, with the foreign keys found in
    /// <paramref name="context"/>.
    /// </summary>
    protected abstract IEnumerable<TDatabaseModel> Map(IEnumerable<TModel> models, EntityMapContext context);

    private Task<IEnumerable<TDatabaseModel>?> GetAllStoredAsync(CancellationToken cancellationToken) =>
        databaseReadService.GetAllAsync<TDatabaseModel>(cancellationToken);

    /// <summary>
    /// Maps the imported models to database models, or returns null when that fails.
    /// </summary>
    private async Task<List<TDatabaseModel>?> CreateImportedDatabaseModelsAsync(
        IReadOnlyList<TModel> importedModels,
        CancellationToken cancellationToken)
    {
        var keyMappings = await databaseReadService.GetKeyMappingsAsync<TDatabaseModel>(cancellationToken);

        if (keyMappings is null)
        {
            return null;
        }

        List<TDatabaseModel> importedDatabaseModels = [.. Map(importedModels, new EntityMapContext(keyMappings))];

        return ValidateForeignKeys(importedDatabaseModels, keyMappings) ? importedDatabaseModels : null;
    }

    /// <summary>
    /// Gives the new imported database models to add and the changed ones to update; unchanged ones are left out.
    /// </summary>
    private void DefineimportedDataToSave(
        List<TDatabaseModel> importedDatabaseModels,
        IEnumerable<TDatabaseModel> existingDatabaseModels,
        out List<TDatabaseModel> databaseModelsToAdd,
        out List<TDatabaseModel> databaseModelsToUpdate)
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

    /// <summary>
    /// Saves the records and the last-call time, also in the limited-call register, in one transaction.
    /// </summary>
    private async Task<bool> SaveInTransactionAsync(
        List<TDatabaseModel> databaseModelsToAdd,
        List<TDatabaseModel> databaseModelsToUpdate,
        string callerName,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
    {
        using var transaction = new TransactionScope(
            TransactionScopeOption.Required,
            TransactionManager.MaximumTimeout,
            TransactionScopeAsyncFlowOption.Enabled);

        var isSaved = await databaseWriteService.SaveAllAsync(
                databaseModelsToAdd,
                databaseModelsToUpdate,
                [],
                cancellationToken)
            && await lastApiCallService.SaveAsync(callerName, calledAtUtc, cancellationToken)
            && limitedCallRegister.SetLastCallTime(callerName, calledAtUtc);

        if (isSaved)
        {
            transaction.Complete();
        }
        else
        {
            PinImportNotSaved(callerName);
        }

        return isSaved;
    }

    /// <summary>
    /// Pins an Error notice and returns false when a referenced unique key is missing from the database.
    /// </summary>
    private bool ValidateForeignKeys(
        List<TDatabaseModel> importedDatabaseModels,
        IReadOnlyDictionary<Type, IReadOnlyDictionary<string, Guid>> keyMappings)
    {
        var missingUniqueKeysByReferencedTable = databaseModelComparer.GetMissingUniqueKeysByReferencedTable(
            importedDatabaseModels,
            keyMappings);

        if (missingUniqueKeysByReferencedTable.Count == 0)
        {
            return true;
        }

        var missingUniqueKeys = string.Join(
            "; ",
            missingUniqueKeysByReferencedTable.Select(pair => $"{pair.Key.Name}: {string.Join(", ", pair.Value)}"));

        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.ForeignKeysMissingHeader,
            string.Format(CultureInfo.CurrentCulture, ForeignKeysMissingFormat, missingUniqueKeys),
            ShowToUser: true,
            null));

        return false;
    }

    /// <summary>
    /// Pins an Error notice that the imported data isn't saved.
    /// </summary>
    private void PinImportNotSaved(string callerName) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.ImportNotSavedHeader,
            string.Format(CultureInfo.CurrentCulture, ImportNotSavedFormat, callerName),
            ShowToUser: true,
            null));
}
