using System.Text.Json;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// Finds, reads, writes and deletes the data file of a limited call.
/// </summary>
public interface ILimitedCallDataFile
{
    /// <summary>
    /// Returns the path of the data file of a limited call.
    /// </summary>
    string GetPath(string callerName);

    /// <summary>
    /// Returns whether a limited call has a data file.
    /// </summary>
    bool Exists(string callerName);

    /// <summary>
    /// Returns the text of the data file of a limited call.
    /// </summary>
    Task<string> ReadAsync(string callerName, CancellationToken cancellationToken);

    /// <summary>
    /// Returns when the data in the data file of a limited call was received, or null when the file can't be read.
    /// </summary>
    Task<DateTime?> ReadTimestampAsync(string callerName, CancellationToken cancellationToken);

    /// <summary>
    /// Writes the data file of a limited call, and replaces it when it exists.
    /// </summary>
    Task WriteAsync(string callerName, string json, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the data file of a limited call, and does nothing when it doesn't exist.
    /// </summary>
    void Delete(string callerName);
}

/// <summary>
/// Finds, reads, writes and deletes the data file of a limited call in the limited call data folder.
/// </summary>
public class LimitedCallDataFile(
    IOptions<SharedSettings> sharedSettings,
    ITextFileReader textFileReader,
    ITextFileWriter textFileWriter) : ILimitedCallDataFile
{
    // Throws when the field Timestamp is missing from the data file.
    private static readonly JsonSerializerOptions TimestampSerializerOptions = new()
    {
        RespectRequiredConstructorParameters = true,
    };

    /// <inheritdoc/>
    public string GetPath(string callerName) =>
        Path.Combine(sharedSettings.Value.LimitedCallDataFolder, $"{callerName}.json");

    /// <inheritdoc/>
    public bool Exists(string callerName) => textFileReader.Exists(GetPath(callerName));

    /// <inheritdoc/>
    public Task<string> ReadAsync(string callerName, CancellationToken cancellationToken) =>
        textFileReader.ReadAsync(GetPath(callerName), cancellationToken);

    /// <inheritdoc/>
    public async Task<DateTime?> ReadTimestampAsync(string callerName, CancellationToken cancellationToken)
    {
        try
        {
            return ParseTimestamp(await ReadAsync(callerName, cancellationToken));
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public Task WriteAsync(string callerName, string json, CancellationToken cancellationToken) =>
        textFileWriter.WriteAsync(GetPath(callerName), json, cancellationToken);

    /// <inheritdoc/>
    public void Delete(string callerName) => textFileWriter.Delete(GetPath(callerName));

    /// <summary>
    /// Returns the timestamp in the text of a data file, or null when the text can't be parsed.
    /// </summary>
    private static DateTime? ParseTimestamp(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<DataFileTimestamp>(json, TimestampSerializerOptions)?.Timestamp;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// The timestamp of a data file, without its other fields.
    /// </summary>
    private sealed record DataFileTimestamp(DateTime Timestamp);
}
