using FantasyInformator.Database.Models;
using FantasyInformator.Domain;
using FantasyInformator.Domain.Enums;

namespace FantasyInformator.Database.Mappers.Support;

/// <summary>
/// Maps the fields every model has: the Id and the state.
/// </summary>
internal static class BaseEntityMapper
{
    extension<TModel>(TModel model)
        where TModel : BaseEntity
    {
        /// <summary>
        /// Copies the Id of <paramref name="databaseModel"/> into this model, and sets its state to Unchanged because
        /// it matches the database.
        /// </summary>
        public TModel MapBase(BaseEntityDb databaseModel)
        {
            model.Id = databaseModel.Id;
            model.State = TrackingState.Unchanged;
            return model;
        }
    }

    extension<TDatabaseModel>(TDatabaseModel databaseModel)
        where TDatabaseModel : BaseEntityDb
    {
        /// <summary>
        /// Copies the Id of <paramref name="model"/> into this database model, which has no state.
        /// </summary>
        public TDatabaseModel MapBase(BaseEntity model)
        {
            databaseModel.Id = model.Id;
            return databaseModel;
        }
    }
}
