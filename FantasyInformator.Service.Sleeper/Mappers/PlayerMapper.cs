using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper player into a <see cref="Player"/> with a team stub that holds only the <c>ExternalId</c>, and
/// throws when its player id or team code is empty.
/// </summary>
internal sealed class PlayerMapper : SleeperMapper<SleeperModels.Player, Player>
{
    protected override Player CreateCopy(SleeperModels.Player input)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.PlayerId);

        if (input.Team is not null)
        {
            ArgumentException.ThrowIfNullOrEmpty(input.Team);
        }

        return new()
        {
            ExternalId = input.PlayerId,
            Name = $"{input.FirstName} {input.LastName}".Trim(),
            CurrentNflTeam = input.Team is null
            ? null
            : new NflTeam { ExternalId = input.Team },
            InjuryStatus = InjuryStatuses.ToInjuryStatus(input.InjuryStatus),
        };
    }
}
