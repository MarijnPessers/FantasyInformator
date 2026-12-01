using FantasyInformator.App.Resources;
using FantasyInformator.State.Store;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// Shows a spinner with the message of the shown spinner while any spinner is active.
/// </summary>
public partial class Spinner : TimeWarpStateComponent
{
    private bool IsSpinnerShown => SpinnerState.IsSpinnerShown;

    private string SpinnerMessage => SpinnerState.ShownSpinner?.Message ?? Texts.DefaultSpinnerMessage;

    private SpinnerState SpinnerState => GetState<SpinnerState>();
}
