using FantasyInformator.App.Components.Styling;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The menu on the left, with a submenu of the import calls and one of the limited calls that have data that isn't saved yet.
/// </summary>
public sealed partial class LeftMenu(LimitedCallerNames limitedCallerNames) : TimeWarpStateComponent
{
    [Parameter, EditorRequired]
    public string CurrentUri { get; set; } = string.Empty;

    private MenuColor? UnsavedDataColor => HasUnsavedData ? MenuColor.Orange : null;

    private string? UnsavedDataMessage => HasUnsavedData ? null : Texts.NoUnsavedDataMessage;

    private IReadOnlyList<UnsavedDataItem> UnsavedDataItems =>
        [.. ApplicationState.LimitedCallsWithUnsavedData.Select(CreateUnsavedDataItem)];

    private bool HasUnsavedData => UnsavedDataItems.Count > 0;

    private ApplicationState ApplicationState => GetState<ApplicationState>();

    /// <summary>
    /// Creates the submenu item of a limited call, which shows the caller name when there is no data name.
    /// </summary>
    private UnsavedDataItem CreateUnsavedDataItem(UnsavedLimitedCall unsavedLimitedCall) =>
        new(
            limitedCallerNames.FindLimitedCall(unsavedLimitedCall.CallerName)?.DataName ?? unsavedLimitedCall.CallerName,
            unsavedLimitedCall.CallerName);

    private sealed record UnsavedDataItem(string DataName, string CallerName)
    {
        public string Href => $"unsaved-data/{CallerName}";
    }
}
