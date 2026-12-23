namespace FantasyInformator.Shared.Files;

/// <summary>
/// Writes and deletes text files, so what changes a file can be replaced in a test.
/// </summary>
public interface ITextFileWriter
{
    /// <summary>
    /// Writes <paramref name="text"/> to the file at <paramref name="path"/>. It creates the folder when it doesn't
    /// exist and replaces the file when it does.
    /// </summary>
    Task WriteAsync(string path, string text, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the file at a path, and does nothing when that file doesn't exist.
    /// </summary>
    void Delete(string path);
}

/// <summary>
/// Writes and deletes text files on the disk.
/// </summary>
public class TextFileWriter : ITextFileWriter
{
    /// <inheritdoc/>
    public async Task WriteAsync(string path, string text, CancellationToken cancellationToken)
    {
        var folder = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(folder))
        {
            _ = Directory.CreateDirectory(folder);
        }

        await File.WriteAllTextAsync(path, text, cancellationToken);
    }

    /// <inheritdoc/>
    public void Delete(string path) => File.Delete(path);
}
