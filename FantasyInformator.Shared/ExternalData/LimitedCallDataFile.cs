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
    /// <inheritdoc/>
    public string GetPath(string callerName) =>
        Path.Combine(sharedSettings.Value.LimitedCallDataFolder, $"{callerName}.json");

    /// <inheritdoc/>
    public bool Exists(string callerName) => textFileReader.Exists(GetPath(callerName));

    /// <inheritdoc/>
    public Task<string> ReadAsync(string callerName, CancellationToken cancellationToken) =>
        textFileReader.ReadAsync(GetPath(callerName), cancellationToken);

    /// <inheritdoc/>
    public Task WriteAsync(string callerName, string json, CancellationToken cancellationToken) =>
        textFileWriter.WriteAsync(GetPath(callerName), json, cancellationToken);

    /// <inheritdoc/>
    public void Delete(string callerName) => textFileWriter.Delete(GetPath(callerName));
}
