namespace FantasyInformator.Shared.Attributes;

/// <summary>
/// Says whether a column is compared when an imported record is compared with the stored one; without it, it is.
/// </summary>
/// <param name="compareOnImport">False: the column is left out of the comparison.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class CompareOnImportAttribute(bool compareOnImport) : Attribute
{
    /// <summary>
    /// False when the column is left out of the comparison.
    /// </summary>
    public bool CompareOnImport { get; } = compareOnImport;
}
