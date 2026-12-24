using FantasyInformator.Database.Mappers.Players;
using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Tests.Mappers.Support;

/// <summary>
/// Tests the finding of Ids by unique key, with NFL teams.
/// </summary>
[TestClass]
public sealed class EntityMapContextTests
{
    private const string NflTeamInDatabase = "TestNflTeamInDatabase";
    private const string MissingNflTeam = "TestMissingNflTeam";

    private static readonly Guid NflTeamId = Guid.NewGuid();

    private EntityMapContext _context = null!;

    /// <summary>
    /// Makes the context with the key mapping of one NFL team.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _context = new EntityMapContext(new Dictionary<Type, IReadOnlyDictionary<string, Guid>>
        {
            [typeof(NflTeamDb)] = new Dictionary<string, Guid> { [NflTeamInDatabase] = NflTeamId },
        });

    /// <summary>
    /// Checks that the Id of the NFL team is returned.
    /// </summary>
    [TestMethod]
    public void FindId_ShouldReturnTheId_WhenTheUniqueKeyIsInTheDatabase()
    {
        var result = _context.FindId<NflTeamDb>(NflTeamInDatabase);

        Assert.AreEqual(NflTeamId, result);
        Assert.IsEmpty(_context.MissingUniqueKeysByReferencedTable);
    }

    /// <summary>
    /// Checks that null is returned and each missing unique key is remembered once.
    /// </summary>
    [TestMethod]
    public void FindId_ShouldReturnNullAndRememberTheUniqueKey_WhenItIsNotInTheDatabase()
    {
        var firstResult = _context.FindId<NflTeamDb>(MissingNflTeam);
        var secondResult = _context.FindId<NflTeamDb>(MissingNflTeam);

        Assert.IsNull(firstResult);
        Assert.IsNull(secondResult);
        Assert.AreSequenceEqual(
            [MissingNflTeam],
            _context.MissingUniqueKeysByReferencedTable[typeof(NflTeamDb)].ToList());
    }

    /// <summary>
    /// Checks that null is returned and nothing is remembered when a part of the unique key is null.
    /// </summary>
    [TestMethod]
    public void FindId_ShouldReturnNullAndRememberNothing_WhenAPartOfTheUniqueKeyIsNull()
    {
        var result = _context.FindId<NflTeamDb>([null]);

        Assert.IsNull(result);
        Assert.IsEmpty(_context.MissingUniqueKeysByReferencedTable);
    }

    /// <summary>
    /// Checks that a mapped player has only the Id of its NFL team when that Id is found.
    /// </summary>
    [TestMethod]
    public void FillNavigationProperty_ShouldLeaveTheNflTeamNull_WhenItsIdIsFound()
    {
        var player = new Player
        {
            ExternalId = "TestPlayerExternalId",
            CurrentNflTeam = new NflTeam { ExternalId = NflTeamInDatabase },
        };

        var result = new PlayerMapper().MapWithNavigationProperties(player, _context);

        Assert.AreEqual(NflTeamId, result.CurrentNflTeamId);
        Assert.IsNull(result.CurrentNflTeam);
    }
}
