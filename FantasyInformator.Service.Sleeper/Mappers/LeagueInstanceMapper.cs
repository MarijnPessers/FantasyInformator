using System.Globalization;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper league into a <see cref="LeagueInstance"/> with a season stub that holds only the <c>Year</c>, and
/// throws when its league id is empty or its season isn't a number.
/// </summary>
internal sealed class LeagueInstanceMapper : SleeperMapper<SleeperModels.League, LeagueInstance>
{
    protected override LeagueInstance Map(SleeperModels.League input, MapContext context)
    {
        ArgumentException.ThrowIfNullOrEmpty(input.LeagueId);

        return new()
        {
            ExternalId = input.LeagueId,
            PreviousExternalId = input.PreviousLeagueId,
            Season = new Season { Year = int.Parse(input.Season, CultureInfo.InvariantCulture) },
        };
    }
}
