namespace FantasyInformator.Shared.CustomExceptions;

/// <summary>
/// Thrown when the last-call time of a limited call isn't known yet, with the call name of that call.
/// </summary>
public sealed class LimitedCallException : Exception
{
    private const string UseCallNameConstructorMessage = "Use the constructor with the call name.";

    /// <summary>
    /// Exists only for CA1032; using it gives a build error, so every exception has a call name.
    /// </summary>
    [Obsolete(UseCallNameConstructorMessage, error: true)]
    public LimitedCallException()
    {
    }

    /// <summary>
    /// Exists only for CA1032; using it gives a build error, so every exception has a call name.
    /// </summary>
    [Obsolete(UseCallNameConstructorMessage, error: true)]
    public LimitedCallException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Exists only for CA1032; using it gives a build error, so every exception has a call name.
    /// </summary>
    [Obsolete(UseCallNameConstructorMessage, error: true)]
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
    /// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>.
    /// </summary>
    public string CallName { get; } = string.Empty;
}
