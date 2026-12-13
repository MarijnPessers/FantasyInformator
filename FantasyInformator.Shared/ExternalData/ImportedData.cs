namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The models a service got from an external service, with the time of the data and, for a limited call, the caller
/// name of the method that got them.
/// </summary>
/// <param name="Data">The models.</param>
/// <param name="Timestamp">The UTC time of the data.</param>
/// <param name="CallerName">The caller name of the method that got the data when it is a limited call, such as
/// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>, so its last-call time is saved under
/// that name. <see langword="null"/> when it is no limited call, so no last-call time is saved.</param>
public record ImportedData<T>(IReadOnlyList<T> Data, DateTime Timestamp, string? CallerName);
