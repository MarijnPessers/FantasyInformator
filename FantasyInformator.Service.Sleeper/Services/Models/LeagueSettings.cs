namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The <c>settings</c> of a league, with only the two keys the application uses.
/// </summary>
internal class LeagueSettings
{
    public int TaxiSlots { get; set; }

    /// <summary>
    /// The number of injured reserve slots.
    /// </summary>
    public int ReserveSlots { get; set; }
}
