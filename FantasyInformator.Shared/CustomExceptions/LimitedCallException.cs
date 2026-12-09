namespace FantasyInformator.Shared.CustomExceptions;

/// <summary>
/// Thrown when the last-call time of a limited call isn't known yet, with the call name of that call.
/// </summary>
/// <param name="callName">The full name of the service method that made the limited call.</param>
/// <param name="message">The message of the exception.</param>
public sealed class LimitedCallException(string callName, string message) : Exception(message)
{
    /// <summary>
    /// The full name of the service method that made the limited call, such as
    /// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>.
    /// </summary>
    public string CallName { get; } = callName;
}
