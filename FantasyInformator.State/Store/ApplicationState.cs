using System.Collections.Immutable;
using FantasyInformator.Domain.Administration;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds data about the whole application: the last API calls, the limited calls with unsaved data and
/// whether it's broken.
/// </summary>
public sealed partial class ApplicationState : State<ApplicationState>
{
    public ImmutableList<LastApiCall> LastApiCalls { get; private set; } = [];

    /// <summary>
    /// The limited calls whose data is received but not yet saved.
    /// </summary>
    public ImmutableList<UnsavedLimitedCall> LimitedCallsWithUnsavedData { get; private set; } = [];

    public bool IsBroken { get; private set; }

    /// <summary>
    /// The critical notice that broke the application, or <see langword="null"/> while it isn't broken.
    /// </summary>
    [CloneShared]
    public Notice? BreakingNotice { get; private set; }

    /// <inheritdoc/>
    public override void Initialize()
    {
        LastApiCalls = [];
        LimitedCallsWithUnsavedData = [];
        IsBroken = false;
        BreakingNotice = null;
    }
}
