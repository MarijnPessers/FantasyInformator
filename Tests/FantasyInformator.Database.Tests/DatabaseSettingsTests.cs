using System.ComponentModel.DataAnnotations;
using AutoFixture;
using FantasyInformator.Database.Settings;

namespace FantasyInformator.Database.Tests;

/// <summary>
/// Tests the validation of <see cref="DatabaseSettings"/>.
/// </summary>
[TestClass]
public class DatabaseSettingsTests
{
    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the settings are valid when <see cref="DatabaseSettings.ConnectionStringApp"/> is filled.
    /// </summary>
    [TestMethod]
    public void Validate_ShouldBeValid_WhenConnectionStringAppIsFilled()
    {
        var options = new DatabaseSettings { ConnectionStringApp = _fixture.Create<string>() };

        var results = Validate(options);

        Assert.IsEmpty(results);
    }

    /// <summary>
    /// Checks that an empty or white-space <see cref="DatabaseSettings.ConnectionStringApp"/> gives one error on it.
    /// </summary>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    public void Validate_ShouldReportConnectionStringApp_WhenConnectionStringAppIsBlank(string connectionString)
    {
        var options = new DatabaseSettings { ConnectionStringApp = connectionString };

        var results = Validate(options);

        Assert.HasCount(1, results);
        Assert.Contains(nameof(DatabaseSettings.ConnectionStringApp), results[0].MemberNames.ToList());
    }

    /// <summary>
    /// Checks that the settings are valid when <see cref="DatabaseSettings.ConnectionStringEF"/> is empty.
    /// </summary>
    [TestMethod]
    public void Validate_ShouldBeValid_WhenConnectionStringEFIsBlank()
    {
        var options = new DatabaseSettings
        {
            ConnectionStringApp = _fixture.Create<string>(),
            ConnectionStringEF = string.Empty,
        };

        var results = Validate(options);

        Assert.IsEmpty(results);
    }

    private static List<ValidationResult> Validate(DatabaseSettings options)
    {
        var results = new List<ValidationResult>();
        _ = Validator.TryValidateObject(options, new ValidationContext(options), results, true);
        return results;
    }
}
