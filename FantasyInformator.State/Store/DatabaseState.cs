using FantasyInformator.State.Enums;
using TimeWarp.State;

namespace FantasyInformator.State.Store;

/// <summary>
/// The state that holds whether the database is awake.
/// </summary>
public sealed partial class DatabaseState : State<DatabaseState>
{
    public DatabaseWakeUpStatus DatabaseWakeUpStatus { get; private set; } = DatabaseWakeUpStatus.NotStarted;

    /// <inheritdoc/>
    public override void Initialize() =>
        DatabaseWakeUpStatus = DatabaseWakeUpStatus.NotStarted;
}
