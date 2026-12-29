using System.Collections.Concurrent;
using FantasyInformator.Shared.Files;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// Keeps text files in memory, and can refuse to write or delete them.
/// </summary>
public sealed class TextFileStandIn : ITextFileReader, ITextFileWriter
{
    private readonly ConcurrentDictionary<string, string> _textByPath = new();

    /// <summary>
    /// Refuses every write when true.
    /// </summary>
    public bool RefusesWrite { get; set; }

    /// <summary>
    /// Refuses every delete when true.
    /// </summary>
    public bool RefusesDelete { get; set; }

    /// <summary>
    /// True when a file was ever written, also when it is deleted now.
    /// </summary>
    public bool IsEverWritten { get; private set; }

    /// <summary>
    /// The text of the last refused write, or null when none was refused.
    /// </summary>
    public string? RefusedText { get; private set; }

    /// <summary>
    /// True when there is a file.
    /// </summary>
    public bool HasFile => !_textByPath.IsEmpty;

    /// <summary>
    /// The text of the only file, and throws when there is none or more than one.
    /// </summary>
    public string OnlyText => _textByPath.Values.Single();

    /// <summary>
    /// Adds a file that was there before the test.
    /// </summary>
    public void Add(string path, string text) => _textByPath[path] = text;

    /// <inheritdoc/>
    public bool Exists(string path) => _textByPath.ContainsKey(path);

    /// <inheritdoc/>
    public Task<string> ReadAsync(string path, CancellationToken cancellationToken) =>
        _textByPath.TryGetValue(path, out var text)
            ? Task.FromResult(text)
            : Task.FromException<string>(new FileNotFoundException("TestFileNotFound", path));

    /// <inheritdoc/>
    public Task WriteAsync(string path, string text, CancellationToken cancellationToken)
    {
        if (RefusesWrite)
        {
            RefusedText = text;

            return Task.FromException(new IOException("TestWriteFailure"));
        }

        IsEverWritten = true;
        _textByPath[path] = text;

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void Delete(string path)
    {
        if (RefusesDelete)
        {
            throw new IOException("TestDeleteFailure");
        }

        _ = _textByPath.TryRemove(path, out _);
    }
}
