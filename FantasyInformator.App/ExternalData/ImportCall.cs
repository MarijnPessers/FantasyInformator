namespace FantasyInformator.App.ExternalData;

/// <summary>
/// The description of an API call that imports data.
/// </summary>
public sealed class ImportCall
{
    /// <summary>
    /// The full name of the service method that makes the call.
    /// </summary>
    public required string CallerName { get; init; }

    /// <summary>
    /// The name of the data the call imports, as shown to the user.
    /// </summary>
    public required string DataName { get; init; }

    /// <summary>
    /// The name of the external service that gives the data.
    /// </summary>
    public required string Source { get; init; }

    /// <summary>
    /// The HTTP method and address of the call, with each value to fill in between angle brackets.
    /// </summary>
    public required string ApiCallExample { get; init; }

    /// <summary>
    /// The names of the tables the import fills.
    /// </summary>
    public required IReadOnlyList<string> Tables { get; init; }

    /// <summary>
    /// The import calls that must be done before this one.
    /// </summary>
    public IReadOnlyList<ImportCall> Dependencies { get; init; } = [];

    /// <summary>
    /// Whether the call is made once for each league instance.
    /// </summary>
    public bool IsMadePerLeagueInstance { get; init; }

    /// <summary>
    /// The page that describes the call.
    /// </summary>
    public string Href => $"import-external-data/{CallerName}";
}
