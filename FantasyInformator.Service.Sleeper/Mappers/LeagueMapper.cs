using System.Globalization;
using FantasyInformator.Domain.Leagues;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Domain.Nfl;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps a Sleeper league to a league, a league instance and league slots, with links as stubs that hold only the key:
/// <c>ExternalId</c>, or <c>Year</c> for a season.
/// </summary>
internal static class LeagueMapper
{
    /// <summary>
    /// Copies <paramref name="league"/> into a <see cref="League"/>, and throws when its name is empty.
    /// </summary>
    public static League ToLeague(SleeperModels.League league)
    {
        ArgumentException.ThrowIfNullOrEmpty(league.Name);

        return new()
        {
            Name = league.Name,
        };
    }

    /// <summary>
    /// Copies <paramref name="league"/> into a <see cref="LeagueInstance"/>, and throws when its league id is empty or
    /// its season isn't a number.
    /// </summary>
    public static LeagueInstance ToLeagueInstance(SleeperModels.League league)
    {
        ArgumentException.ThrowIfNullOrEmpty(league.LeagueId);

        return new()
        {
            ExternalId = league.LeagueId,
            Season = new Season { Year = int.Parse(league.Season, CultureInfo.InvariantCulture) },
        };
    }

    /// <summary>
    /// Returns how often each slot occurs in <c>roster_positions</c> of <paramref name="league"/>, plus IR and taxi
    /// from its settings, and throws when a slot code is empty.
    /// </summary>
    public static List<LeagueSlot> ToLeagueSlots(SleeperModels.League league)
    {
        foreach (var slotCode in league.RosterPositions)
        {
            ArgumentException.ThrowIfNullOrEmpty(slotCode);
        }

        List<(string Code, int Count)> slotCounts = [.. league.RosterPositions
            .GroupBy(s => s)
            .Select(g => (Code: g.Key, Count: g.Count()))];

        if (league.Settings.ReserveSlots > 0)
        {
            slotCounts.Add((SlotCodes.InjuredReserve, league.Settings.ReserveSlots));
        }

        if (league.Settings.TaxiSlots > 0)
        {
            slotCounts.Add((SlotCodes.Taxi, league.Settings.TaxiSlots));
        }

        return [.. slotCounts
            .Select(x => new LeagueSlot
            {
                Slot = new Slot { ExternalId = x.Code },
                Count = x.Count,
            })];
    }
}
