namespace FantasyInformator.Shared.Database.Helpers;

/// <summary>
/// Helps with unique keys that have more than one field.
/// </summary>
public static class UniqueKeyHelper
{
    private const char Separator = '\u001F';

    /// <summary>
    /// Concatenates the fields of a unique key into one text.
    /// </summary>
    public static string ConcatenateFields(IEnumerable<object?> values) =>
        string.Join(Separator, values);
}
