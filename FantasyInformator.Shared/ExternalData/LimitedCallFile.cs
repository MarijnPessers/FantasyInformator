namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The content of the file that holds the data of a limited call until it is saved.
/// </summary>
/// <typeparam name="TRaw">The data of the external call, as the external service gives it.</typeparam>
/// <param name="Timestamp">The UTC time of the data.</param>
/// <param name="Data">The data of the external call, not mapped.</param>
public record LimitedCallFile<TRaw>(DateTime Timestamp, TRaw? Data);
