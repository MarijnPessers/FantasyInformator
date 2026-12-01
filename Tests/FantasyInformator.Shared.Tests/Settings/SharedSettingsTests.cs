using System.ComponentModel.DataAnnotations;
using AutoFixture;
using FantasyInformator.Shared.Settings;

namespace FantasyInformator.Shared.Tests.Settings;

/// <summary>
/// Tests the validation of <see cref="SharedSettings"/>.
/// </summary>
[TestClass]
public class SharedSettingsTests
{
    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the settings are valid when <see cref="SharedSettings.SleeperUsername"/> is filled.
    /// </summary>
    [TestMethod]
    public void Validate_ShouldBeValid_WhenSleeperUsernameIsFilled()
    {
        var options = new SharedSettings { SleeperUsername = _fixture.Create<string>() };

        var results = Validate(options);

        Assert.IsEmpty(results);
    }

    /// <summary>
    /// Checks that an empty or white-space <see cref="SharedSettings.SleeperUsername"/> gives one error on it.
    /// </summary>
    [TestMethod]
    [DataRow("")]
    [DataRow(" ")]
    public void Validate_ShouldReportSleeperUsername_WhenSleeperUsernameIsBlank(string sleeperUsername)
    {
        var options = new SharedSettings { SleeperUsername = sleeperUsername };

        var results = Validate(options);

        Assert.HasCount(1, results);
        Assert.Contains(nameof(SharedSettings.SleeperUsername), results[0].MemberNames.ToList());
    }

    private static List<ValidationResult> Validate(SharedSettings options)
    {
        var results = new List<ValidationResult>();
        _ = Validator.TryValidateObject(options, new ValidationContext(options), results, true);
        return results;
    }
}
