using FantasyInformator.Domain.Lineups;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="LeagueSlotsMapper"/>.
/// </summary>
[TestClass]
public class LeagueSlotsMapperTests
{
    private const string QuarterbackCode = "QB";
    private const string FlexCode = "FLEX";
    private const string BenchCode = "BN";
    private const string InjuredReserveCode = "IR";
    private const string TaxiCode = "TAX";

    private LeagueSlotsMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _mapper = new LeagueSlotsMapper();

    /// <summary>
    /// Checks that roster positions QB, QB, FLEX, BN, BN and BN give 2 QB, 1 FLEX and 3 BN.
    /// </summary>
    [TestMethod]
    public void Map_ShouldCountEachRosterPosition_WhenLeagueIsGiven()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode, QuarterbackCode, FlexCode, BenchCode, BenchCode, BenchCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 0, TaxiSlots = 0 },
        };

        var result = _mapper.Map(league);

        Assert.HasCount(3, result);
        Assert.AreEqual(2, CountOf(result, QuarterbackCode));
        Assert.AreEqual(1, CountOf(result, FlexCode));
        Assert.AreEqual(3, CountOf(result, BenchCode));
    }

    /// <summary>
    /// Checks that 2 reserve slots and 3 taxi slots in the settings give 2 IR and 3 TAX.
    /// </summary>
    [TestMethod]
    public void Map_ShouldAddReserveAndTaxiSlots_WhenLeagueHasThem()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 2, TaxiSlots = 3 },
        };

        var result = _mapper.Map(league);

        Assert.HasCount(3, result);
        Assert.AreEqual(2, CountOf(result, InjuredReserveCode));
        Assert.AreEqual(3, CountOf(result, TaxiCode));
    }

    /// <summary>
    /// Checks that no reserve or taxi slots in the settings give no IR or TAX.
    /// </summary>
    [TestMethod]
    public void Map_ShouldNotReturnReserveAndTaxiSlots_WhenLeagueHasNone()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 0, TaxiSlots = 0 },
        };

        var result = _mapper.Map(league);

        Assert.HasCount(1, result);
    }

    /// <summary>
    /// Checks that an empty slot code in the roster positions throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenSlotCodeIsEmpty()
    {
        var league = new SleeperModels.League { RosterPositions = [string.Empty] };

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(league));
    }

    private static int CountOf(List<LeagueSlot> leagueSlots, string slotCode) =>
        leagueSlots.Single(x => x.Slot!.ExternalId == slotCode).Count;
}
