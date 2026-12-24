using FantasyInformator.App.ExternalData;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Controls;

#warning LastCallsPerLeague shows the external id of a league, because State doesn't hold the leagues yet.

/// <summary>
/// The table with the last call of each league.
/// </summary>
public sealed partial class LastCallsPerLeague
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<LastCall> LastCalls { get; set; } = [];
}
