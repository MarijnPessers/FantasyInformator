namespace FantasyInformator.Tool.MapGenerator;

/// <summary>
/// An error in the arguments or the models that stops the Map generator.
/// </summary>
public sealed class MapGeneratorException : Exception
{
    /// <summary>
    /// Makes the exception without a message.
    /// </summary>
    public MapGeneratorException()
    {
    }

    /// <summary>
    /// Makes the exception with a message.
    /// </summary>
    public MapGeneratorException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Makes the exception with a message and its cause.
    /// </summary>
    public MapGeneratorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
