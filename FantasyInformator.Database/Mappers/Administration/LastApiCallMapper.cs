using FantasyInformator.Database.Models.Administration;
using AppAdministration = FantasyInformator.Domain.Administration;

namespace FantasyInformator.Database.Mappers.Administration;

internal static class LastApiCallMapper
{
    extension(LastApiCallDb? lastApiCall)
    {
        /// <summary>
        /// Copies this database model into a model, or returns null when there is none, without a context because it
        /// has no tracking fields and no navigation properties.
        /// </summary>
        public AppAdministration.LastApiCall? Map() =>
            lastApiCall is null
                ? null
                : new AppAdministration.LastApiCall
                {
                    CallerName = lastApiCall.CallerName,
                    LeagueInstanceExternalId = lastApiCall.LeagueInstanceExternalId,
                    CalledAtUtc = lastApiCall.CalledAtUtc,
                };
    }
}
