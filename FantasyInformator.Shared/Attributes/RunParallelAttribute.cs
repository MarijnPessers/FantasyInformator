namespace FantasyInformator.Shared.Attributes;

/// <summary>
/// Says whether a method may run while another run of the same method is busy; without it, it may.
/// </summary>
/// <param name="runParallel">False: a second run waits until the first one ends.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class RunParallelAttribute(bool runParallel) : Attribute
{
    /// <summary>
    /// False when a second run of the method waits until the first one ends.
    /// </summary>
    public bool RunParallel { get; } = runParallel;
}
