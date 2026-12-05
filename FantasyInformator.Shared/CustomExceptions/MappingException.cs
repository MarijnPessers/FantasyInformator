namespace FantasyInformator.Shared.CustomExceptions;

/// <summary>
/// A mapping error, with the class of the original, the class of the copy and the property that caused it.
/// </summary>
public sealed class MappingException : Exception
{
    /// <summary>
    /// Makes the exception without a message or classes.
    /// </summary>
    public MappingException()
    {
    }

    /// <summary>
    /// Makes the exception with only a message.
    /// </summary>
    public MappingException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Makes the exception with only a message and its cause.
    /// </summary>
    public MappingException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Makes the exception with the classes of the original and the copy.
    /// </summary>
    public MappingException(string message, Type sourceType, Type? targetType)
        : this(message, sourceType, targetType, null, null)
    {
    }

    /// <summary>
    /// Makes the exception with the classes and the property that is the cause.
    /// </summary>
    public MappingException(string message, Type sourceType, Type? targetType, string propertyName)
        : this(message, sourceType, targetType, propertyName, null)
    {
    }

    /// <summary>
    /// Makes the exception with the classes, the property when one property is the cause, and the cause.
    /// </summary>
    public MappingException(
        string message,
        Type sourceType,
        Type? targetType,
        string? propertyName,
        Exception? innerException)
        : base(message, innerException)
    {
        SourceType = sourceType;
        TargetType = targetType;
        PropertyName = propertyName;
    }

    public Type? SourceType { get; }

    public Type? TargetType { get; }

    public string? PropertyName { get; }
}
