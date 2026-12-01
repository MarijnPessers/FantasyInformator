using System.Globalization;
using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Domain.Players;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps Sleeper users and rosters to owners, fantasy teams and rostered players, with links as stubs that hold only
/// the <c>ExternalId</c>.
/// </summary>
internal static class FantasyTeamMapper
{
    /// <summary>
    /// Copies <paramref name="user"/> into an <see cref="Owner"/>, and throws when its user id is empty.
    /// </summary>
    public static Owner ToOwner(SleeperModels.User user)
    {
        ArgumentException.ThrowIfNullOrEmpty(user.UserId);

        return new()
        {
            ExternalId = user.UserId,
            Name = user.DisplayName,
        };
    }

    /// <summary>
    /// Copies <paramref name="leagueUser"/> into an <see cref="Owner"/>, and throws when its user id is empty.
    /// </summary>
    public static Owner ToOwner(SleeperModels.LeagueUser leagueUser)
    {
        ArgumentException.ThrowIfNullOrEmpty(leagueUser.UserId);

        return new()
        {
            ExternalId = leagueUser.UserId,
            Name = leagueUser.DisplayName,
        };
    }

    /// <summary>
    /// Copies <paramref name="roster"/> into a <see cref="FantasyTeam"/> with the team name of
    /// <paramref name="leagueUser"/>, empty when there is none, and throws when the owner id is empty.
    /// </summary>
    public static FantasyTeam ToFantasyTeam(
        SleeperModels.Roster roster,
        SleeperModels.LeagueUser? leagueUser)
    {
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

    /// <summary>
    /// Returns a <see cref="RosteredPlayer"/> in its slot for each player of <paramref name="roster"/>, and throws when
    /// a player id or slot code is empty, or a starter's place is beyond the starting slots.
    /// </summary>
    public static List<RosteredPlayer> ToRosteredPlayers(
        SleeperModels.Roster roster,
        IReadOnlyList<string> rosterPositions)
    {
        foreach (var playerId in roster.Players)
        {
            ArgumentException.ThrowIfNullOrEmpty(playerId);
        }

        foreach (var slotCode in rosterPositions)
        {
            ArgumentException.ThrowIfNullOrEmpty(slotCode);
        }

        List<string> startingSlots = [.. rosterPositions.Where(x => x != SlotCodes.Bench)];

        return [.. roster.Players
            .Select(x => new RosteredPlayer
            {
                Player = new Player { ExternalId = x },
                Slot = new Slot { ExternalId = FindSlotCode(roster, x, startingSlots) },
            })];
    }

    /// <summary>
    /// Returns the slot code of <paramref name="playerId"/>: for a starter the slot at the same place in
    /// <paramref name="startingSlots"/>, IR for reserve, TAX for taxi, and the bench for every other player.
    /// </summary>
    private static string FindSlotCode(SleeperModels.Roster roster, string playerId, List<string> startingSlots)
    {
        var starterIndex = roster.Starters.IndexOf(playerId);

        return starterIndex switch
        {
            >= 0 => startingSlots[starterIndex],
            _ when roster.Reserve.Contains(playerId) => SlotCodes.InjuredReserve,
            _ when roster.Taxi.Contains(playerId) => SlotCodes.Taxi,
            _ => SlotCodes.Bench,
        };
    }
}
