using System.ComponentModel.DataAnnotations;

namespace FantasyInformator.Database.Settings;

/// <summary>
/// The settings the Database project needs, read from the <see cref="SectionName"/> section.
/// </summary>
public class DatabaseSettings
{
    public const string SectionName = "Database";

    /// <summary>
    /// The connection string of the user that reads and writes data while the application runs.
    /// </summary>
    [Required]
    public string ConnectionStringApp { get; set; } = string.Empty;

    /// <summary>
    /// The connection string of the user that creates and changes tables, for migrations.
    /// </summary>
    public string ConnectionStringEF { get; set; } = string.Empty;

    /// <summary>
    /// The folder where limited-call data is written as a JSON file before each save, and stays when the save fails.
    /// </summary>
    public string LimitedCallDataFolder { get; set; } = string.Empty;

    /// <summary>
    /// How long the database gets to answer before it counts as unavailable.
    /// </summary>
    public TimeSpan WakeUpTimeout { get; set; } = TimeSpan.FromMinutes(2);
}
