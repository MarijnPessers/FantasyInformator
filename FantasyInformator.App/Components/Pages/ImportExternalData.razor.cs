using FantasyInformator.App.Extensions;
using FantasyInformator.App.ExternalData;
using FantasyInformator.App.Resources;
using FantasyInformator.Domain.Administration;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Pages;

/// <summary>
/// The page about one import call.
/// </summary>
public sealed partial class ImportExternalData(LimitedCallerNames limitedCallerNames) : TimeWarpStateComponent
{
    [Parameter]
    public string CallerName { get; set; } = string.Empty;

    private ImportCall? ImportCall =>
        ImportCalls.All.FirstOrDefault(importCall => importCall.CallerName == CallerName);

    private bool IsSeason => ImportCall == ImportCalls.Season;

    private bool ShowLastCallPerLeague => IsMadePerLeagueInstance && LastCalls.Count > 0;

    private IReadOnlyList<LastCall> LastCalls =>
    [
        .. ApplicationState.LastApiCalls
            .Where(lastApiCall => lastApiCall.CallerName == CallerName)
            .Select(CreateLastCall),
    ];

    private string ReceivedText => LastCallWithoutLeague?.ReceivedText ?? Texts.ImportTimeUnknown;

    private string AgeText => LastCallWithoutLeague?.AgeText ?? Texts.ImportTimeUnknown;

    /// <summary>
    /// The last call when the call isn't made per league instance, or null when it was never made.
    /// </summary>
    private LastCall? LastCallWithoutLeague =>
        !IsMadePerLeagueInstance && LastCalls is [var lastCall, ..] ? lastCall : null;

    private string MinimumTimeText => MinimumTime?.ToLargestUnitText() ?? Texts.ImportNoMinimumTime;

    /// <summary>
    /// The time that must pass before the data may be reloaded, or null when it may be reloaded at any time.
    /// </summary>
    private TimeSpan? MinimumTime => limitedCallerNames.FindLimitedCall(CallerName)?.Timeout;

    private DateTime OpenedAtUtc { get; set; }

    private bool IsMadePerLeagueInstance => ImportCall?.IsMadePerLeagueInstance == true;

    private ApplicationState ApplicationState => GetState<ApplicationState>();

    /// <inheritdoc/>
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        OpenedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a last call with its age and whether its data can be reloaded.
    /// </summary>
    private LastCall CreateLastCall(LastApiCall lastApiCall)
    {
        var age = OpenedAtUtc - lastApiCall.CalledAtUtc;

        return new LastCall(
            lastApiCall.LeagueInstanceExternalId,
            lastApiCall.CalledAtUtc,
            age,
            IsOldEnoughToReload(age));
    }

    /// <summary>
    /// Returns whether data of this age is old enough to be reloaded.
    /// </summary>
    private bool IsOldEnoughToReload(TimeSpan age) =>
        MinimumTime is not { } minimumTime || age >= minimumTime;
}
