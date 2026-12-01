namespace FantasyInformator.Migrator.Settings;

/// <summary>
/// The settings of the Migrator, read from the <see cref="SectionName"/> section.
/// </summary>
public class MigratorSettings
{
    public const string SectionName = "Migrator";

    /// <summary>
    /// The folder of the Database project, absolute or relative.
    /// </summary>
    public string DatabaseProjectPath { get; set; } = string.Empty;

    /// <summary>
    /// The folder of the startup project for <c>dotnet ef</c>, the app that registers the database context.
    /// </summary>
    public string StartupProjectPath { get; set; } = string.Empty;
}
