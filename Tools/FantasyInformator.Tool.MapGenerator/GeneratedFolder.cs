namespace FantasyInformator.Tool.MapGenerator;

/// <summary>
/// Writes the generated files to a folder.
/// </summary>
public static class GeneratedFolder
{
    /// <summary>
    /// Makes <paramref name="folder"/> hold exactly <paramref name="files"/>, and writes only the files whose source
    /// changed, so the build can skip the others. Every file gets LF line endings.
    /// </summary>
    /// <param name="files">The source of each file, by file name.</param>
    public static void Update(string folder, IReadOnlyDictionary<string, string> files)
    {
        _ = Directory.CreateDirectory(folder);

        foreach (var path in Directory.GetFiles(folder).Where(x => !files.ContainsKey(Path.GetFileName(x))))
        {
            File.Delete(path);
        }

        foreach (var (fileName, sourceText) in files)
        {
            var path = Path.Combine(folder, fileName);
            var source = sourceText.ReplaceLineEndings("\n");

            if (!File.Exists(path) || File.ReadAllText(path) != source)
            {
                File.WriteAllText(path, source);
            }
        }
    }
}
