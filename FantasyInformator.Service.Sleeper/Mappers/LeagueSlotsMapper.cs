using FantasyInformator.Domain.Lineups;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Returns how often each slot occurs in <c>roster_positions</c> of a Sleeper league, plus IR and taxi from its
/// settings, with slot stubs that hold only the <c>ExternalId</c>, and throws when a slot code is empty.
/// </summary>
internal sealed class LeagueSlotsMapper : SleeperMapper<SleeperModels.League, List<LeagueSlot>>
{
    protected override List<LeagueSlot> Map(SleeperModels.League input, MapContext context)
    {
        foreach (var slotCode in input.RosterPositions)
        {
            ArgumentException.ThrowIfNullOrEmpty(slotCode);
        }

        List<(string Code, int Count)> slotCounts = [.. input.RosterPositions
            .GroupBy(s => s)
            .Select(g => (Code: g.Key, Count: g.Count()))];

        if (input.Settings.ReserveSlots > 0)
        {
            slotCounts.Add((SlotCodes.InjuredReserve, input.Settings.ReserveSlots));
        }

        if (input.Settings.TaxiSlots > 0)
        {
            slotCounts.Add((SlotCodes.Taxi, input.Settings.TaxiSlots));
        }

        return [.. slotCounts
            .Select(x => new LeagueSlot
            {
                Slot = new Slot { ExternalId = x.Code },
                Count = x.Count,
            })];
    }
}
