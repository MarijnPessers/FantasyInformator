using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Shared.Attributes;

/// <summary>
/// Marks a method of a <see cref="LimitedCallService"/> as a limited call, which may only be made once per
/// <see cref="Timeout"/>.
/// </summary>
/// <param name="dataName">What the call gets, such as "Test players".</param>
/// <param name="loadInstruction">How the user gets unsaved data of this call into the database.</param>
/// <param name="timeoutMilliseconds">The timeout in milliseconds; 1 day when left out.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class LimitedCallAttribute(
    string dataName,
    string loadInstruction,
    long timeoutMilliseconds = 86_400_000) : Attribute
{
    /// <summary>
    /// The name of what the call gets, to show to the user.
    /// </summary>
    public string DataName { get; } = dataName;

    /// <summary>
    /// How the user gets unsaved data of this call into the database, to show to the user.
    /// </summary>
    public string LoadInstruction { get; } = loadInstruction;

    /// <summary>
    /// The timeout in milliseconds.
    /// </summary>
    public long TimeoutMilliseconds { get; } = timeoutMilliseconds;

    /// <summary>
    /// The time that must pass after a call before the next call may be made.
    /// </summary>
    public TimeSpan Timeout { get; } = TimeSpan.FromMilliseconds(timeoutMilliseconds);
}
