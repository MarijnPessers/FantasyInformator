using TimeWarp.State;

namespace FantasyInformator.State.Tests.CircularReferenceDemo;

/// <summary>
/// The first of two demo states whose handlers call each other.
/// </summary>
public sealed partial class AState : State<AState>
{
    /// <inheritdoc/>
    public override void Initialize() { }
}
