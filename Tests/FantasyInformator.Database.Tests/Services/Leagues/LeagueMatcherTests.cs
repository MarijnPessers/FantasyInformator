using FantasyInformator.Database.Services.Leagues;
using FantasyInformator.Domain.Leagues;

namespace FantasyInformator.Database.Tests.Services.Leagues;

/// <summary>
/// Tests the league matcher.
/// </summary>
[TestClass]
public class LeagueMatcherTests
{
    private const string LeagueName = "TestLeague";
    private const string ExistingExternalId = "TestExistingId";
    private const string ImportedExternalId = "TestImportedId";

    private League _existingLeague = null!;

    /// <summary>
    /// Makes the existing league.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _existingLeague = new League { Id = Guid.NewGuid(), ExternalId = ExistingExternalId, Name = LeagueName };

    /// <summary>
    /// Checks that a league instance gets the league of the existing league instance of the season before.
    /// </summary>
    [TestMethod]
    public void SetLeagues_ShouldSetTheExistingLeague_WhenTheSeasonBeforeExists()
    {
        var imported = CreateImportedLeagueInstance(previousExternalId: ExistingExternalId);
        var existing = CreateExistingLeagueInstance(previousExternalId: null);

        LeagueMatcher.SetLeagues([imported], [existing], [_existingLeague]);

        Assert.AreSame(_existingLeague, imported.League);
    }

    /// <summary>
    /// Checks that a league instance gets the league of the existing league instance of the season after.
    /// </summary>
    [TestMethod]
    public void SetLeagues_ShouldSetTheExistingLeague_WhenTheSeasonAfterExists()
    {
        var imported = CreateImportedLeagueInstance(previousExternalId: null);
        var existing = CreateExistingLeagueInstance(previousExternalId: ImportedExternalId);

        LeagueMatcher.SetLeagues([imported], [existing], [_existingLeague]);

        Assert.AreSame(_existingLeague, imported.League);
    }

    /// <summary>
    /// Checks that a league instance keeps its own league when another league has the same name.
    /// </summary>
    [TestMethod]
    public void SetLeagues_ShouldKeepItsOwnLeague_WhenOnlyTheNameIsTheSame()
    {
        var imported = CreateImportedLeagueInstance(previousExternalId: null);
        var ownLeague = imported.League;
        var existing = CreateExistingLeagueInstance(previousExternalId: null);

        LeagueMatcher.SetLeagues([imported], [existing], [_existingLeague]);

        Assert.AreSame(ownLeague, imported.League);
    }

    /// <summary>
    /// Returns an imported league instance with a league of its own.
    /// </summary>
    private static LeagueInstance CreateImportedLeagueInstance(string? previousExternalId) =>
        new()
        {
            ExternalId = ImportedExternalId,
            PreviousExternalId = previousExternalId,
            League = new League { ExternalId = ImportedExternalId, Name = LeagueName },
        };

    /// <summary>
    /// Returns a league instance of the existing league.
    /// </summary>
    private LeagueInstance CreateExistingLeagueInstance(string? previousExternalId) =>
        new()
        {
            ExternalId = ExistingExternalId,
            PreviousExternalId = previousExternalId,
            LeagueId = _existingLeague.Id,
        };
}
