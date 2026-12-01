using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the spinners that are started and not ended yet.
/// </summary>
public sealed partial class SpinnerState : State<SpinnerState>
{
    public List<ActiveSpinner> ActiveSpinners { get; private set; } = [];

    public bool IsSpinnerShown => ActiveSpinners.Count > 0;

    /// <summary>
    /// The spinner whose message is shown: the one started first, or null when no spinner is active.
    /// </summary>
    public ActiveSpinner? ShownSpinner => ActiveSpinners.FirstOrDefault();

    /// <inheritdoc/>
    public override void Initialize() =>
        ActiveSpinners = [];

    /// <summary>
    /// A spinner that is started and not ended yet.
    /// </summary>
    public record ActiveSpinner(Guid SpinnerId, string? Message);
}
