namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// Marks a method of a <see cref="LimitedCallService"/> as a limited call, which may only be made once per timespan.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class LimitedCallAttribute : Attribute;
