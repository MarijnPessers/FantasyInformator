using AutoFixture;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="RosteredPlayersMapper"/>.
/// </summary>
[TestClass]
public class RosteredPlayersMapperTests
{
    private const string QuarterbackCode = "QB";
    private const string FlexCode = "FLEX";
    private const string BenchCode = "BN";
    private const string InjuredReserveCode = "IR";
    private const string TaxiCode = "TAX";

    private Fixture _fixture = null!;
    private RosteredPlayersMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new RosteredPlayersMapper();
    }

    /// <summary>
    /// Checks that the starters get QB and FLEX in order, the reserve gets IR, the taxi gets TAX, and the rest gets BN.
    /// </summary>
    [TestMethod]
    public void Map_ShouldGiveEachPlayerTheirSlot_WhenRosterIsGiven()
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(5)];
        var roster = new SleeperModels.Roster
        {
            Players = playerIds,
            Starters = [playerIds[0], playerIds[1]],
            Reserve = [playerIds[2]],
            Taxi = [playerIds[3]],
        };
        List<string> rosterPositions = [QuarterbackCode, FlexCode, BenchCode, BenchCode];

        var result = _mapper.Map((roster, rosterPositions));

        var slotCodeByPlayer = result.ToDictionary(
            r => r.Player!.ExternalId,
            r => r.Slot!.ExternalId);
        Assert.AreEqual(QuarterbackCode, slotCodeByPlayer[playerIds[0]]);
        Assert.AreEqual(FlexCode, slotCodeByPlayer[playerIds[1]]);
        Assert.AreEqual(InjuredReserveCode, slotCodeByPlayer[playerIds[2]]);
        Assert.AreEqual(TaxiCode, slotCodeByPlayer[playerIds[3]]);
        Assert.AreEqual(BenchCode, slotCodeByPlayer[playerIds[4]]);
    }

    /// <summary>
    /// Checks that two starters with one starting slot throw an <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenThereAreMoreStartersThanStartingSlots()
    {
        List<string> playerIds = [.. _fixture.CreateMany<string>(2)];
        var roster = new SleeperModels.Roster { Players = playerIds, Starters = playerIds };
        List<string> rosterPositions = [QuarterbackCode, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _mapper.Map((roster, rosterPositions)));
    }

    /// <summary>
    /// Checks that an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var roster = new SleeperModels.Roster { Players = [string.Empty] };
        List<string> rosterPositions = [QuarterbackCode, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((roster, rosterPositions)));
    }

    /// <summary>
    /// Checks that an empty slot code in the roster positions throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenSlotCodeIsEmpty()
    {
        var roster = new SleeperModels.Roster { Players = [_fixture.Create<string>()] };
        List<string> rosterPositions = [string.Empty, BenchCode];

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((roster, rosterPositions)));
    }
}
