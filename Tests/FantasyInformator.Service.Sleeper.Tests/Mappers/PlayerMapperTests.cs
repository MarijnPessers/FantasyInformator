using AutoFixture;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Service.Sleeper.Mappers;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="PlayerMapper"/>.
/// </summary>
[TestClass]
public class PlayerMapperTests
{
    private const string RunningBackCode = "RB";
    private const string WideReceiverCode = "WR";
    private const string UnknownStatus = "SomeOtherStatus";

    private Fixture _fixture = null!;

    /// <summary>
    /// Makes the Fixture.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _fixture = new Fixture();

    /// <summary>
    /// Checks that the player id and team are copied, and the first and last name become one name.
    /// </summary>
    [TestMethod]
    public void ToPlayer_ShouldMapExternalIdNameAndTeam_WhenPlayerIsGiven()
    {
        var player = _fixture.Create<SleeperModels.Player>();

        var result = PlayerMapper.ToPlayer(player);

        Assert.AreEqual(player.PlayerId, result.ExternalId);
        Assert.AreEqual($"{player.FirstName} {player.LastName}", result.Name);
        Assert.AreEqual(player.Team, result.CurrentNflTeam!.ExternalId);
    }

    /// <summary>
    /// Checks that a player without a team gives no current NFL team.
    /// </summary>
    [TestMethod]
    public void ToPlayer_ShouldLeaveNflTeamNull_WhenPlayerHasNoTeam()
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.Team = null;

        var result = PlayerMapper.ToPlayer(player);

        Assert.IsNull(result.CurrentNflTeam);
    }

    /// <summary>
    /// Checks that an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToPlayer_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.PlayerId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => PlayerMapper.ToPlayer(player));
    }

    /// <summary>
    /// Checks that an empty team throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToPlayer_ShouldThrow_WhenTeamIsEmpty()
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.Team = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => PlayerMapper.ToPlayer(player));
    }

    /// <summary>
    /// Checks that each injury status gives its <see cref="InjuryStatus"/>, and that only IR, PUP and OUT make the
    /// player IR eligible.
    /// </summary>
    [TestMethod]
    [DataRow(InjuryStatuses.InjuredReserve, InjuryStatus.IR, true)]
    [DataRow(InjuryStatuses.PhysicallyUnableToPerform, InjuryStatus.PUP, true)]
    [DataRow(InjuryStatuses.Out, InjuryStatus.OUT, true)]
    [DataRow(InjuryStatuses.Questionable, InjuryStatus.Q, false)]
    [DataRow(InjuryStatuses.Doubtful, InjuryStatus.D, false)]
    [DataRow(UnknownStatus, InjuryStatus.None, false)]
    [DataRow(null, InjuryStatus.None, false)]
    public void ToPlayer_ShouldMapStatusAndIrEligibility_WhenInjuryStatusIsGiven(
        string? injuryStatus,
        InjuryStatus expectedStatus,
        bool expectedIrEligible)
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.InjuryStatus = injuryStatus;

        var result = PlayerMapper.ToPlayer(player);

        Assert.AreEqual(expectedStatus, result.InjuryStatus);
        Assert.AreEqual(expectedIrEligible, result.IsIrEligible);
    }

    /// <summary>
    /// Checks that RB as the position and in the fantasy positions gives RB once, next to WR.
    /// </summary>
    [TestMethod]
    public void ToPlayerPositions_ShouldReturnEachOnce_WhenPositionIsAlsoInFantasyPositions()
    {
        var player = new SleeperModels.Player
        {
            Position = RunningBackCode,
            FantasyPositions = [RunningBackCode, WideReceiverCode],
        };

        var result = PlayerMapper.ToPlayerPositions(player);

        Assert.AreSequenceEqual(
            [RunningBackCode, WideReceiverCode], result.Select(x => x.Position!.Abbreviation).ToList(), SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that a player without a position gets the fantasy positions.
    /// </summary>
    [TestMethod]
    public void ToPlayerPositions_ShouldUseFantasyPositions_WhenThereIsNoPosition()
    {
        var player = new SleeperModels.Player
        {
            Position = null,
            FantasyPositions = [WideReceiverCode],
        };

        var result = PlayerMapper.ToPlayerPositions(player);

        Assert.HasCount(1, result);
        Assert.AreEqual(WideReceiverCode, result[0].Position!.Abbreviation);
    }

    /// <summary>
    /// Checks that an empty position code throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToPlayerPositions_ShouldThrow_WhenPositionCodeIsEmpty()
    {
        var player = new SleeperModels.Player
        {
            Position = null,
            FantasyPositions = [string.Empty],
        };

        _ = Assert.ThrowsExactly<ArgumentException>(() => PlayerMapper.ToPlayerPositions(player));
    }

    /// <summary>
    /// Checks that a stat line of the home team gives a home game, with the player id and game id copied.
    /// </summary>
    [TestMethod]
    public void ToGameAppearance_ShouldSetIsHomeToTrue_WhenTeamIsHomeTeam()
    {
        var game = CreateGame();
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.Team = game.Home;

        var result = PlayerMapper.ToGameAppearance(statLine, game);

        Assert.IsTrue(result.IsHome);
        Assert.AreEqual(statLine.PlayerId, result.Player!.ExternalId);
        Assert.AreEqual(statLine.GameId, result.Game!.ExternalId);
    }

    /// <summary>
    /// Checks that a stat line of the away team gives an away game.
    /// </summary>
    [TestMethod]
    public void ToGameAppearance_ShouldSetIsHomeToFalse_WhenTeamIsAwayTeam()
    {
        var game = CreateGame();
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.Team = game.Away;

        var result = PlayerMapper.ToGameAppearance(statLine, game);

        Assert.IsFalse(result.IsHome);
    }

    /// <summary>
    /// Checks that a stat line with an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void ToGameAppearance_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var game = CreateGame();
        var statLine = _fixture.Create<SleeperModels.StatLine>();
        statLine.PlayerId = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => PlayerMapper.ToGameAppearance(statLine, game));
    }

    private SleeperModels.Game CreateGame() =>
        new()
        {
            GameId = _fixture.Create<string>(),
            Home = _fixture.Create<string>(),
            Away = _fixture.Create<string>(),
        };
}
