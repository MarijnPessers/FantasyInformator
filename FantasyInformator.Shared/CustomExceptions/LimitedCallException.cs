namespace FantasyInformator.Shared.CustomExceptions;

/// <summary>
/// Thrown by a service when the last-call time of its limited call isn't known yet, with the call name of that call.
/// </summary>
public sealed class LimitedCallException : Exception
{
    /// <summary>
    /// Makes the exception without a message or call name.
    /// </summary>
    public LimitedCallException()
    {
    }

    /// <summary>
    /// Makes the exception with only a message.
    /// </summary>
    public LimitedCallException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Makes the exception with only a message and its cause.
    /// </summary>
    public LimitedCallException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Makes the exception with the call name of the limited call.
    /// </summary>
    public LimitedCallException(string callName, string message)
        : base(message) =>
        CallName = callName;

    /// <summary>
    /// The full name of the service method that made the limited call, such as
    /// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>, or null when the exception was
    /// made without it.
    /// </summary>
    public string? CallName { get; }
}
