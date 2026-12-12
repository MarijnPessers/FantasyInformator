namespace FantasyInformator.Database.Schema.Definitions;

/// <summary>
/// The column sizes, so a column has the same size in every table and no text column becomes nvarchar(max), which
/// can't be indexed.
/// </summary>
public static class ColumnSizes
{
    public const int ExternalId = 64;

    public const int Name = 200;

    public const int Abbreviation = 16;

    public const int CallerName = 100;

    public const int InjuryStatus = 16;

    /// <summary>
    /// The total number of digits of a score.
    /// </summary>
    public const int ScorePrecision = 10;

    public const int ScoreScale = 4;
}
