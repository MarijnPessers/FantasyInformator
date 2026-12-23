using System.Globalization;
using FantasyInformator.App.Extensions;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Pages;

/// <summary>
/// The page about the unsaved data of one limited call.
/// </summary>
public sealed partial class UnsavedData(
    LimitedCallerNames limitedCallerNames,
    ILimitedCallDataFile limitedCallDataFile) : TimeWarpStateComponent
{
    private const string ReceivedFormat = "d MMMM yyyy, HH:mm";

    [Parameter]
    public string CallerName { get; set; } = string.Empty;

    private string DataName => LimitedCall?.DataName ?? CallerName;

    private bool HasLoadInstruction => LoadInstruction is not null;

    private string? LoadInstruction => LimitedCall?.LoadInstruction;

    private string ReceivedText => CreateReceivedText();

    private string AgeText => CreateAgeText();

    private bool ShowReloadLabel => Age is not null && LimitedCall is not null;

    private bool CanReload => IsOldEnoughToReload();

    private string MinimumTimeText => CreateMinimumTimeText();

    private string FileLocation { get; set; } = string.Empty;

    private DateTime OpenedAtUtc { get; set; }

    private TimeSpan? Age => OpenedAtUtc - ReceivedAtUtc;

    private DateTime? ReceivedAtUtc =>
        ApplicationState.LimitedCallsWithUnsavedData
            .FirstOrDefault(unsavedLimitedCall => unsavedLimitedCall.CallerName == CallerName)
            ?.ReceivedAtUtc;

    private LimitedCallAttribute? LimitedCall => limitedCallerNames.FindLimitedCall(CallerName);

    private ApplicationState ApplicationState => GetState<ApplicationState>();

    /// <inheritdoc/>
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        OpenedAtUtc = DateTime.UtcNow;
        LoadFileLocation();
    }

    /// <summary>
    /// Creates the text of the local date and time at which the data was received.
    /// </summary>
    private string CreateReceivedText() =>
        ReceivedAtUtc?.ToLocalTime().ToString(ReceivedFormat, CultureInfo.InvariantCulture)
        ?? Texts.UnsavedDataTimeUnknown;

    /// <summary>
    /// Creates the text of how old the data was when the page was opened.
    /// </summary>
    private string CreateAgeText() =>
        Age?.ToLargestUnitText() ?? Texts.UnsavedDataTimeUnknown;

    /// <summary>
    /// Returns whether the data is old enough to be reloaded.
    /// </summary>
    private bool IsOldEnoughToReload() =>
        Age >= LimitedCall?.Timeout;

    /// <summary>
    /// Creates the text of the time that must pass before the data may be reloaded.
    /// </summary>
    private string CreateMinimumTimeText() =>
        LimitedCall?.Timeout.ToLargestUnitText() ?? Texts.UnsavedDataTimeUnknown;

    /// <summary>
    /// Loads the path of the data file.
    /// </summary>
    private void LoadFileLocation() =>
        FileLocation = limitedCallDataFile.GetPath(CallerName);
}
