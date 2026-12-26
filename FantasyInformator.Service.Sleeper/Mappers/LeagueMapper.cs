using FantasyInformator.Domain.Leagues;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper league into a <see cref="League"/>, and throws when its league id or name is empty.
/// </summary>
internal sealed class LeagueMapper : SleeperMapper<SleeperModels.League, League>
{
    protected override League Map(SleeperModels.League input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.LeagueId);
        ArgumentException.ThrowIfNullOrEmpty(input.Name);

        return new()
        {
            ExternalId = input.LeagueId,
            Name = input.Name,
        };
    }
}
