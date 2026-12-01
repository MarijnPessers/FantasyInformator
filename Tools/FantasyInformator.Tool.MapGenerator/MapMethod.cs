namespace FantasyInformator.Tool.MapGenerator;

/// <summary>
/// A Map method to generate, by the full names of its source and target classes.
/// </summary>
public sealed record MapMethod(string Source, string Target)
{
    /// <summary>
    /// The name of the source class, without its namespace.
    /// </summary>
    public string SourceName =>
        Source.Split('.')[^1];
}
