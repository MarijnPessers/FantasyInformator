using System.Collections.Concurrent;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Holds one lock per state.
/// </summary>
public class StateLocks
{
    public ConcurrentDictionary<Type, SemaphoreSlim> LockByStateType { get; } = new();
}
