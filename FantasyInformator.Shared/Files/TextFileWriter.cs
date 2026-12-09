namespace FantasyInformator.Shared.Files;

/// <summary>
/// Writes text to files on the disk.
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
}
