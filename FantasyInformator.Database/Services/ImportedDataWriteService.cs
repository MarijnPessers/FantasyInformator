using System.Globalization;
using System.Text;
using System.Transactions;
using FantasyInformator.Database.Models;
using FantasyInformator.Database.Resources;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Database.Services;

/// <summary>
/// The database service that writes imported data.
/// </summary>
internal interface IImportedDataWriteService
{
    /// <summary>
    /// Saves the database models and the last-call time in one transaction, and returns false when that fails.
    /// </summary>
    Task<bool> SaveAllAsync<TDatabaseModel>(
        IReadOnlyList<TDatabaseModel> databaseModelsToAdd,
        IReadOnlyList<TDatabaseModel> databaseModelsToUpdate,
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
        where TDatabaseModel : BaseEntityDb;
}

/// <summary>
/// Writes imported data and its last-call time to the database.
/// </summary>
internal class ImportedDataWriteService(
    IDatabaseWriteService databaseWriteService,
    ILastApiCallService lastApiCallService,
    INoticeBoard noticeBoard) : IImportedDataWriteService
{
    private static readonly CompositeFormat ImportNotSavedFormat =
        CompositeFormat.Parse(Texts.ImportNotSavedMessage);

    /// <inheritdoc/>
    public async Task<bool> SaveAllAsync<TDatabaseModel>(
        IReadOnlyList<TDatabaseModel> databaseModelsToAdd,
        IReadOnlyList<TDatabaseModel> databaseModelsToUpdate,
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
        where TDatabaseModel : BaseEntityDb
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
            && await lastApiCallService.SaveAsync(
                callerName,
                leagueInstanceExternalId,
                calledAtUtc,
                cancellationToken);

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
