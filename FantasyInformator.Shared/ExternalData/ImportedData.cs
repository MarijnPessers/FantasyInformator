namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The data a service got from an external service, with its time and the caller name of the method that got it.
/// </summary>
/// <param name="Data">The data.</param>
/// <param name="Timestamp">The UTC time of the data.</param>
/// <param name="CallerName">The name to save the last-call time under; null until the data is mapped to models.</param>
public record ImportedData<T>(IReadOnlyList<T> Data, DateTime Timestamp, string? CallerName)
{
    /// <summary>
    /// The league instance to save the last-call time under; empty when the league id isn't part of the call.
    /// </summary>
    public string LeagueInstanceExternalId { get; init; } = string.Empty;
}
