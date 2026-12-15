using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Shared.Attributes;

/// <summary>
/// Marks a method of a <see cref="LimitedCallService"/> as a limited call, which may only be made once per
/// <see cref="Timeout"/>.
/// </summary>
/// <param name="timeoutMilliseconds">The timeout in milliseconds; 1 day when left out.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class LimitedCallAttribute(long timeoutMilliseconds = 86_400_000) : Attribute
{
    /// <summary>
    /// The timeout in milliseconds.
    /// </summary>
    public long TimeoutMilliseconds { get; } = timeoutMilliseconds;

    /// <summary>
    /// The time that must pass after a call before the next call may be made.
    /// </summary>
    public TimeSpan Timeout { get; } = TimeSpan.FromMilliseconds(timeoutMilliseconds);
}
