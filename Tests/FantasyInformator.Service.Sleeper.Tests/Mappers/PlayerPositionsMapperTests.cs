using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="PlayerPositionsMapper"/>.
/// </summary>
[TestClass]
public class PlayerPositionsMapperTests
{
    private const string RunningBackCode = "RB";
    private const string WideReceiverCode = "WR";

    private PlayerPositionsMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _mapper = new PlayerPositionsMapper();

    /// <summary>
    /// Checks that RB as the position and in the fantasy positions gives RB once, next to WR.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnEachOnce_WhenPositionIsAlsoInFantasyPositions()
    {
        var player = new SleeperModels.Player
        {
            Position = RunningBackCode,
            FantasyPositions = [RunningBackCode, WideReceiverCode],
        };

        var result = _mapper.Map(player);

        Assert.AreSequenceEqual(
            [RunningBackCode, WideReceiverCode], result.Select(x => x.Position!.Abbreviation).ToList(), SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that a player without a position gets the fantasy positions.
    /// </summary>
    [TestMethod]
    public void Map_ShouldUseFantasyPositions_WhenThereIsNoPosition()
    {
        var player = new SleeperModels.Player
        {
            Position = null,
            FantasyPositions = [WideReceiverCode],
        };

        var result = _mapper.Map(player);

        Assert.HasCount(1, result);
        Assert.AreEqual(WideReceiverCode, result[0].Position!.Abbreviation);
    }

    /// <summary>
    /// Checks that an empty position code throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenPositionCodeIsEmpty()
    {
        var player = new SleeperModels.Player
        {
            Position = null,
            FantasyPositions = [string.Empty],
        };

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map(player));
    }
}
