using System.Globalization;
using FantasyInformator.App.ExternalData;
using FantasyInformator.App.Resources;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Pages;

#warning ImportExternalData shows the external id of a league, because State doesn't hold the leagues yet.

/// <summary>
/// The page about one import call.
/// </summary>
public sealed partial class ImportExternalData : TimeWarpStateComponent
{
    [Parameter]
    public string CallerName { get; set; } = string.Empty;

    private ImportCall? ImportCall =>
        ImportCalls.All.FirstOrDefault(importCall => importCall.CallerName == CallerName);

    private bool HasDependencies => ImportCall?.Dependencies.Count > 0;

    private string LastCallLabel =>
        IsMadePerLeagueInstance ? Texts.ImportLastCallPerLeagueLabel : Texts.ImportLastCallLabel;

    private bool ShowLastCallPerLeague => IsMadePerLeagueInstance && LastCalls.Count > 0;

    private IReadOnlyList<LastCall> LastCalls =>
    [
        .. ApplicationState.LastApiCalls
            .Where(lastApiCall => lastApiCall.CallerName == CallerName)
            .Select(lastApiCall => new LastCall(lastApiCall.LeagueInstanceExternalId, lastApiCall.CalledAtUtc)),
    ];

    private string LastCallText =>
        LastCalls is [var lastCall, ..] ? lastCall.CalledAtText : Texts.ImportLastCallUnknown;

    private bool IsMadePerLeagueInstance => ImportCall?.IsMadePerLeagueInstance == true;

    private ApplicationState ApplicationState => GetState<ApplicationState>();

    private sealed record LastCall(string LeagueInstanceExternalId, DateTime CalledAtUtc)
    {
        private const string CalledAtFormat = "d MMMM yyyy, HH:mm";

        public string CalledAtText =>
            CalledAtUtc.ToLocalTime().ToString(CalledAtFormat, CultureInfo.InvariantCulture);
    }
}
