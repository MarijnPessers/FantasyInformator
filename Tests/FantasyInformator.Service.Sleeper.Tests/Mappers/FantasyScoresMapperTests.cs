using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="FantasyScoresMapper"/>.
/// </summary>
[TestClass]
public class FantasyScoresMapperTests
{
    private Fixture _fixture = null!;
    private FantasyScoresMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new FantasyScoresMapper();
    }

    /// <summary>
    /// Checks that 12.5 points stay 12.5, null points stay null, and 0 points stay 0.
    /// </summary>
    [TestMethod]
    public void Map_ShouldKeepNullAndZeroApart_WhenPointsAreNullOrZero()
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(3)];
        var matchup = new SleeperModels.Matchup
        {
            PlayersPoints = new Dictionary<string, double?>
            {
                [playerIds[0]] = 12.5,
                [playerIds[1]] = null,
                [playerIds[2]] = 0,
            },
        };

        var result = _mapper.Map(matchup);

        var pointsByPlayer = result.ToDictionary(
            f => f.GameAppearance!.Player!.ExternalId,
            f => f.Points);
        Assert.AreEqual(12.5m, pointsByPlayer[playerIds[0]]);
        Assert.IsNull(pointsByPlayer[playerIds[1]]);
        Assert.AreEqual(0m, pointsByPlayer[playerIds[2]]);
    }

    /// <summary>
    /// Checks that a matchup without players gives an empty list.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnEmptyList_WhenThereAreNoPlayers()
    {
        var matchup = new SleeperModels.Matchup();

        var result = _mapper.Map(matchup);

        Assert.IsEmpty(result);
    }

    /// <summary>
    /// Checks that an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var matchup = new SleeperModels.Matchup
        {
            PlayersPoints = new Dictionary<string, double?> { [string.Empty] = 0 },
        };

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(matchup));
    }
}
