using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.State.Store;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The menu on the left, with a submenu of the limited calls that have data that isn't saved yet.
/// </summary>
public sealed partial class LeftMenu(LimitedCallerNames limitedCallerNames) : TimeWarpStateComponent
{
    private bool HasUnsavedData => UnsavedDataItems.Count > 0;

    private string UnsavedDataColorClasses =>
        HasUnsavedData
            ? "border-dls-gray-600 border-l-dls-toast-warning bg-dls-gray-700 group-open:border-dls-toast-warning group-open:bg-dls-toast-warning/20 group-has-aria-[current=page]:border-dls-toast-warning group-has-aria-[current=page]:bg-dls-toast-warning/20"
            : "border-transparent";

    private IReadOnlyList<UnsavedDataItem> UnsavedDataItems =>
        [.. ApplicationState.LimitedCallsWithUnsavedData.Select(CreateUnsavedDataItem)];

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
