using FantasyInformator.Domain.FantasyTeams;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Returns a <see cref="RosteredPlayer"/> in its slot for each player of a Sleeper roster, with stubs that hold only the
/// <c>ExternalId</c>, and throws when a player id or slot code is empty, or a starter's place is beyond the starting
/// slots.
/// </summary>
internal sealed class RosteredPlayersMapper
    : SleeperMapper<(SleeperModels.Roster Roster, IReadOnlyList<string> RosterPositions), List<RosteredPlayer>>
{
    protected override List<RosteredPlayer> Map(
        (SleeperModels.Roster Roster, IReadOnlyList<string> RosterPositions) input,
        MapContext context)
    {
        var (roster, rosterPositions) = input;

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
