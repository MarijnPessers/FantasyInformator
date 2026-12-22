using System.Collections.Immutable;
using FantasyInformator.Shared.SessionRecords.Notices;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds the notices pinned in one user session.
/// </summary>
public sealed partial class NoticeState : State<NoticeState>
{
    [CloneShared]
    public ImmutableList<Notice> Notices { get; private set; } = [];

    /// <inheritdoc/>
    public override void Initialize() =>
        Notices = [];
}
