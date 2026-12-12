namespace FantasyInformator.Shared.CustomExceptions;

/// <summary>
/// Thrown when the last-call time of a limited call isn't known yet, with the caller name of that call.
/// </summary>
/// <param name="callerName">The full name of the service method that made the limited call.</param>
/// <param name="message">The message of the exception.</param>
public sealed class LimitedCallException(string callerName, string message) : Exception(message)
{
    /// <summary>
    /// The full name of the service method that made the limited call, such as
    /// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>.
    /// </summary>
    public string CallerName { get; } = callerName;
}
