using FantasyInformator.Domain.FantasyTeams;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the owners and the focus owner.
/// </summary>
public sealed partial class OwnerState : State<OwnerState>
{
    [CloneShared]
    public List<Owner> Owners { get; private set; } = [];

    /// <summary>
    /// The owner with the focus owner name of the settings, or null when no owner has that name.
    /// </summary>
    [CloneShared]
    public Owner? FocusOwner { get; private set; }

    /// <inheritdoc/>
    public override void Initialize()
    {
        Owners = [];
        FocusOwner = null;
    }
}
