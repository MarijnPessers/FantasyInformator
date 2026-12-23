namespace FantasyInformator.Shared.Files;

/// <summary>
/// Finds and reads text files, so what reads a file can be replaced in a test.
/// </summary>
public interface ITextFileReader
{
    /// <summary>
    /// Returns whether there is a file at a path.
    /// </summary>
    bool Exists(string path);

    /// <summary>
    /// Returns the text of the file at a path.
    /// </summary>
    Task<string> ReadAsync(string path, CancellationToken cancellationToken);
}

/// <summary>
/// Finds and reads text files on the disk.
/// </summary>
public class TextFileReader : ITextFileReader
{
    /// <inheritdoc/>
    public bool Exists(string path) => File.Exists(path);

    /// <inheritdoc/>
    public Task<string> ReadAsync(string path, CancellationToken cancellationToken) =>
        File.ReadAllTextAsync(path, cancellationToken);
}
