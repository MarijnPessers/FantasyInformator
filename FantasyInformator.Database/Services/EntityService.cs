using FantasyInformator.Domain;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Shared.Database;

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
    Task<IEnumerable<TModel>?> GetAll(CancellationToken cancellationToken);

    /// <summary>
    /// Saves <paramref name="models"/> in one transaction by their tracking state: New is added, Pending updated, Deleted
    /// removed and Unchanged skipped. Returns false when the save fails.
    /// </summary>
    Task<bool> SaveAll(IEnumerable<TModel> models, CancellationToken cancellationToken);
}

/// <summary>
/// The database service for one class of models and its database model, with a <see cref="GetAll"/> and a
/// <see cref="SaveAll"/> that a derived class may override.
/// </summary>
internal abstract class EntityService<TModel, TDatabaseModel>(
    IDatabaseReadService databaseReadService,
    IDatabaseWriteService databaseWriteService) : IEntityService<TModel>
    where TModel : BaseEntity
    where TDatabaseModel : class
{
    /// <inheritdoc/>
    public virtual async Task<IEnumerable<TModel>?> GetAll(CancellationToken cancellationToken) =>
        await databaseReadService.GetAll<TDatabaseModel>(cancellationToken) is { } databaseModels
            ? CreateModels(databaseModels)
            : null;

    /// <inheritdoc/>
    public virtual Task<bool> SaveAll(IEnumerable<TModel> models, CancellationToken cancellationToken)
    {
        // Leaves out the models that are skipped, so they're never mapped.
        var changes = models
            .Select(model => (Model: model, Action: FindSaveAction(model)))
            .Where(change => change.Action is not SaveAction.Skip)
            .ToList();

        var databaseModels = CreateDatabaseModels(changes.Select(change => change.Model));

        return databaseWriteService.SaveAll(
            [.. changes.Zip(databaseModels, (change, databaseModel) => (change.Action, databaseModel))],
            cancellationToken);
    }

    /// <summary>
    /// Returns the models copied from <paramref name="databaseModels"/>.
    /// </summary>
    protected abstract IEnumerable<TModel> CreateModels(IEnumerable<TDatabaseModel> databaseModels);

    /// <summary>
    /// Returns the database models copied from <paramref name="models"/>, in the same order.
    /// </summary>
    protected abstract IEnumerable<TDatabaseModel> CreateDatabaseModels(IEnumerable<TModel> models);

    private static SaveAction FindSaveAction(TModel model) => model.State switch
    {
        TrackingState.New => SaveAction.Add,
        TrackingState.Pending => SaveAction.Update,
        TrackingState.Deleted => SaveAction.Delete,
        TrackingState.Unchanged => SaveAction.Skip,
        _ => SaveAction.Skip,
    };
}
