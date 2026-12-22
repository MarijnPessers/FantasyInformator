using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper league user into an <see cref="Owner"/>, and throws when its user id is empty.
/// </summary>
internal sealed class OwnerFromLeagueUserMapper : SleeperMapper<SleeperModels.LeagueUser, Owner>
{
    protected override Owner Map(SleeperModels.LeagueUser input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.UserId);

        return new()
        {
            ExternalId = input.UserId,
            Name = input.DisplayName,
        };
    }
}
