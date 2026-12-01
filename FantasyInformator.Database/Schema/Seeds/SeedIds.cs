using System.Security.Cryptography;
using System.Text;

namespace FantasyInformator.Database.Schema.Seeds;

/// <summary>
/// The fixed ids and date of the seed data, so a new migration doesn't show a change in it.
/// </summary>
public static class SeedIds
{
    private const int GuidByteCount = 16;
    private const string DatabaseModelSuffix = "Db";

    public static readonly DateTime SeedDateUtc = new(2026, 11, 8, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Returns the same id for the same <paramref name="table"/> and <paramref name="key"/>, leaving out the
    /// <c>Db</c> ending of the table so the ids stay as they were.
    /// </summary>
    /// <param name="table">The name of the database model, such as <c>nameof(SlotDb)</c>.</param>
    public static Guid For(string table, string key) =>
        new(SHA256.HashData(Encoding.UTF8.GetBytes($"{WithoutSuffix(table)}:{key}")).AsSpan(0, GuidByteCount));

    private static string WithoutSuffix(string name) =>
        name.EndsWith(DatabaseModelSuffix, StringComparison.Ordinal) ? name[..^DatabaseModelSuffix.Length] : name;
}
