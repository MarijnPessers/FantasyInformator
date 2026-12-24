using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The dropdown with the years of all seasons, which changes the picked year.
/// </summary>
public sealed partial class YearDropdown(ISender<ClientPipeline> sender) : TimeWarpStateComponent
{
    private bool HasYears => SeasonState.AllSeasons.Count > 0;

    private int? Year => SeasonState.Year;

    /// <summary>
    /// The years of all seasons, the biggest first.
    /// </summary>
    private IReadOnlyList<int> Years => [.. SeasonState.AllSeasons.OrderDescending()];

    private SeasonState SeasonState => GetState<SeasonState>();

    /// <summary>
    /// Changes the picked year.
    /// </summary>
    private async Task ChangeYearAsync(int? year)
    {
        if (year is { } pickedYear)
        {
            await sender.Send(new SeasonState.ChangeYearAction(pickedYear), CancellationToken.None);
        }
    }
}
