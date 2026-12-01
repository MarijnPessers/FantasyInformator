using AutoFixture;
using FantasyInformator.Domain.Lineups;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="LeagueMapper"/>.
/// </summary>
[TestClass]
public class LeagueMapperTests
{
    private const string QuarterbackCode = "QB";
    private const string FlexCode = "FLEX";
    private const string BenchCode = "BN";
    private const string InjuredReserveCode = "IR";
    private const string TaxiCode = "TAX";

    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the name of the league is copied.
    /// </summary>
    [TestMethod]
    public void ToLeague_ShouldMapName_WhenLeagueIsGiven()
    {
        var league = _fixture.Create<SleeperModels.League>();

        var result = LeagueMapper.ToLeague(league);

        Assert.AreEqual(league.Name, result.Name);
    }

    /// <summary>
    /// Checks that an empty league name throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToLeague_ShouldThrow_WhenNameIsEmpty()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Name = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => LeagueMapper.ToLeague(league));
    }

    /// <summary>
    /// Checks that the league id is copied and the season "2025" becomes the year 2025.
    /// </summary>
    [TestMethod]
    public void ToLeagueInstance_ShouldMapExternalIdAndSeasonYear_WhenLeagueIsGiven()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Season = "2025";

        var result = LeagueMapper.ToLeagueInstance(league);

        Assert.AreEqual(league.LeagueId, result.ExternalId);
        Assert.AreEqual(2025, result.Season!.Year);
    }

    /// <summary>
    /// Checks that a season that is not a number throws a <see cref="FormatException"/>.
    /// </summary>
    [TestMethod]
    public void ToLeagueInstance_ShouldThrow_WhenSeasonIsNotANumber()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.Season = _fixture.Create<string>();

        _ = Assert.ThrowsExactly<FormatException>(() => LeagueMapper.ToLeagueInstance(league));
    }

    /// <summary>
    /// Checks that an empty league id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToLeagueInstance_ShouldThrow_WhenLeagueIdIsEmpty()
    {
        var league = _fixture.Create<SleeperModels.League>();
        league.LeagueId = string.Empty;
        league.Season = "2025";

        _ = Assert.ThrowsExactly<ArgumentException>(() => LeagueMapper.ToLeagueInstance(league));
    }

    /// <summary>
    /// Checks that roster positions QB, QB, FLEX, BN, BN and BN give 2 QB, 1 FLEX and 3 BN.
    /// </summary>
    [TestMethod]
    public void ToLeagueSlots_ShouldCountEachRosterPosition_WhenLeagueIsGiven()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode, QuarterbackCode, FlexCode, BenchCode, BenchCode, BenchCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 0, TaxiSlots = 0 },
        };

        var result = LeagueMapper.ToLeagueSlots(league);

        Assert.HasCount(3, result);
        Assert.AreEqual(2, CountOf(result, QuarterbackCode));
        Assert.AreEqual(1, CountOf(result, FlexCode));
        Assert.AreEqual(3, CountOf(result, BenchCode));
    }

    /// <summary>
    /// Checks that 2 reserve slots and 3 taxi slots in the settings give 2 IR and 3 TAX.
    /// </summary>
    [TestMethod]
    public void ToLeagueSlots_ShouldAddReserveAndTaxiSlots_WhenLeagueHasThem()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 2, TaxiSlots = 3 },
        };

        var result = LeagueMapper.ToLeagueSlots(league);

        Assert.HasCount(3, result);
        Assert.AreEqual(2, CountOf(result, InjuredReserveCode));
        Assert.AreEqual(3, CountOf(result, TaxiCode));
    }

    /// <summary>
    /// Checks that no reserve or taxi slots in the settings give no IR or TAX.
    /// </summary>
    [TestMethod]
    public void ToLeagueSlots_ShouldNotReturnReserveAndTaxiSlots_WhenLeagueHasNone()
    {
        var league = new SleeperModels.League
        {
            RosterPositions = [QuarterbackCode],
            Settings = new SleeperModels.LeagueSettings { ReserveSlots = 0, TaxiSlots = 0 },
        };

        var result = LeagueMapper.ToLeagueSlots(league);

        Assert.HasCount(1, result);
    }

    /// <summary>
    /// Checks that an empty slot code in the roster positions throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToLeagueSlots_ShouldThrow_WhenSlotCodeIsEmpty()
    {
        var league = new SleeperModels.League { RosterPositions = [string.Empty] };

        _ = Assert.ThrowsExactly<ArgumentException>(() => LeagueMapper.ToLeagueSlots(league));
    }

    private static int CountOf(List<LeagueSlot> leagueSlots, string slotCode) =>
        leagueSlots.Single(x => x.Slot!.ExternalId == slotCode).Count;
}
