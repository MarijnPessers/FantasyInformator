using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper user into an <see cref="Owner"/>, and throws when its user id is empty.
/// </summary>
internal sealed class OwnerFromUserMapper : SleeperMapper<SleeperModels.User, Owner>
{
    protected override Owner Map(SleeperModels.User input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.UserId);

        return new()
        {
            ExternalId = input.UserId,
            Name = input.DisplayName,
        };
    }
}
