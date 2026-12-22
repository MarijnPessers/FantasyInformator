using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper player and its player id into a <see cref="Player"/> with a team stub that holds only the
/// <c>ExternalId</c>, and throws when its player id or team code is empty. Sleeper gives the player id as the key of
/// the player in its answer, not as a field of the player, so the key is part of the input.
/// </summary>
internal sealed class PlayerMapper : SleeperMapper<(string PlayerId, SleeperModels.Player Player), Player>
{
    protected override Player Map((string PlayerId, SleeperModels.Player Player) input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.PlayerId);

        if (input.Player.Team is not null)
        {
            ArgumentException.ThrowIfNullOrEmpty(input.Player.Team);
        }

        return new()
        {
            ExternalId = input.PlayerId,
            Name = $"{input.Player.FirstName} {input.Player.LastName}".Trim(),
            CurrentNflTeam = input.Player.Team is null
            ? null
            : new NflTeam { ExternalId = input.Player.Team },
            InjuryStatus = InjuryStatuses.ToInjuryStatus(input.Player.InjuryStatus),
        };
    }
}
