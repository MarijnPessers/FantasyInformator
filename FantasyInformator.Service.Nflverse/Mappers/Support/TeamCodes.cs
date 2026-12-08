namespace FantasyInformator.Service.Nflverse.Mappers.Support;

/// <summary>
/// The team codes where nflverse differs from Sleeper, as far as seen.
/// </summary>
public static class TeamCodes
{
    private static readonly Dictionary<string, string> SleeperCodeByNflverseCode = new()
    {
        ["LA"] = "LAR",
    };

    /// <summary>
    /// Returns the Sleeper code of <paramref name="nflverseCode"/>, which is the same code when it doesn't differ.
    /// </summary>
    public static string ToSleeperCode(string nflverseCode) =>
        SleeperCodeByNflverseCode.GetValueOrDefault(nflverseCode, nflverseCode);
}
