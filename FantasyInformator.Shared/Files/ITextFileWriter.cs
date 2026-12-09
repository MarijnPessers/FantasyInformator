namespace FantasyInformator.Shared.Files;

/// <summary>
/// Writes text to files, so what writes a file can be replaced in a test.
/// </summary>
public interface ITextFileWriter
{
    /// <summary>
    /// Writes <paramref name="text"/> to the file at <paramref name="path"/>. It creates the folder when it doesn't
    /// exist and replaces the file when it does.
    /// </summary>
    Task WriteAsync(string path, string text, CancellationToken cancellationToken);
}
