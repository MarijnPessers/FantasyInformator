namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Holds the name of the HTTP client that calls the Sleeper API, so its registration and every Sleeper service use the
/// same name.
/// </summary>
public static class SleeperHttpClient
{
    /// <summary>
    /// The name of the HTTP client whose address is the <c>BaseUrl</c> of the Sleeper settings.
    /// </summary>
    public const string Name = "SleeperApi";
}
