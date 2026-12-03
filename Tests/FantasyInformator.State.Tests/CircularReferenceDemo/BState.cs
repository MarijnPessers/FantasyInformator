using TimeWarp.State;

namespace FantasyInformator.State.Tests.CircularReferenceDemo;

/// <summary>
/// The second of two demo states whose handlers call each other.
/// </summary>
public sealed partial class BState : State<BState>
{
    /// <inheritdoc/>
    public override void Initialize() { }
}
