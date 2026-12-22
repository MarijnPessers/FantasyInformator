using System.Globalization;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper roster into a <see cref="FantasyTeam"/> with the team name of its league user, empty when there is
/// none, and an owner stub that holds only the <c>ExternalId</c>, and throws when the owner id is empty.
/// </summary>
internal sealed class FantasyTeamMapper
    : SleeperMapper<(SleeperModels.Roster Roster, SleeperModels.LeagueUser? LeagueUser), FantasyTeam>
{
    protected override FantasyTeam Map(
        (SleeperModels.Roster Roster, SleeperModels.LeagueUser? LeagueUser) input,
        MapContext context)
    {
        var (roster, leagueUser) = input;

        if (roster.OwnerId is not null)
        {
            ArgumentException.ThrowIfNullOrEmpty(roster.OwnerId);
        }

        return new()
        {
            ExternalId = roster.RosterId.ToString(CultureInfo.InvariantCulture),
            Owner = roster.OwnerId is null
                ? null
                : new Owner { ExternalId = roster.OwnerId },
            Name = leagueUser?.Metadata.TeamName ?? string.Empty,
        };
    }
}
