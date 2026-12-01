using FantasyInformator.Database.Models.Administration;
using AppAdministration = FantasyInformator.Domain.Administration;

namespace FantasyInformator.Database.Mappers.Administration;

internal static class LastSleeperCallMapper
{
    extension(LastSleeperCallDb? lastSleeperCall)
    {
        /// <summary>
        /// Copies this database model into a model, or returns null when there is none, without a context because it
        /// has no tracking fields and no links.
        /// </summary>
        public AppAdministration.LastSleeperCall? Map() =>
            lastSleeperCall is null
                ? null
                : new AppAdministration.LastSleeperCall
                {
                    CallName = lastSleeperCall.CallName,
                    CalledAtUtc = lastSleeperCall.CalledAtUtc,
                };
    }
}
