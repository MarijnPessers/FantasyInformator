using AutoFixture;
using FantasyInformator.Domain.Enums;
using FantasyInformator.Service.Sleeper.Mappers;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Tests.Mappers;

/// <summary>
/// Tests <see cref="PlayerMapper"/>.
/// </summary>
[TestClass]
public class PlayerMapperTests
{
    private const string UnknownStatus = "SomeOtherStatus";

    private Fixture _fixture = null!;
    private string _playerId = null!;
    private PlayerMapper _mapper = null!;

    /// <summary>
    /// Makes the Fixture, a player id and the mapper.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _playerId = _fixture.Create<string>();
        _mapper = new PlayerMapper();
    }

    /// <summary>
    /// Checks that the player id and team are copied, and the first and last name become one name.
    /// </summary>
    [TestMethod]
    public void Map_ShouldMapExternalIdNameAndTeam_WhenPlayerIsGiven()
    {
        var player = _fixture.Create<SleeperModels.Player>();

        var result = _mapper.Map((_playerId, player));

        Assert.AreEqual(_playerId, result.ExternalId);
        Assert.AreEqual($"{player.FirstName} {player.LastName}", result.Name);
        Assert.AreEqual(player.Team, result.CurrentNflTeam!.ExternalId);
    }

    /// <summary>
    /// Checks that a player without a team gives no current NFL team.
    /// </summary>
    [TestMethod]
    public void Map_ShouldLeaveNflTeamNull_WhenPlayerHasNoTeam()
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.Team = null;

        var result = _mapper.Map((_playerId, player));

        Assert.IsNull(result.CurrentNflTeam);
    }

    /// <summary>
    /// Checks that an empty player id throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenPlayerIdIsEmpty()
    {
        var player = _fixture.Create<SleeperModels.Player>();

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((string.Empty, player)));
    }

    /// <summary>
    /// Checks that an empty team throws an <see cref="ArgumentException"/>.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrow_WhenTeamIsEmpty()
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.Team = string.Empty;

        _ = Assert.ThrowsExactly<ArgumentException>(() => _mapper.Map((_playerId, player)));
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
    public void Map_ShouldMapStatusAndIrEligibility_WhenInjuryStatusIsGiven(
        string? injuryStatus,
        InjuryStatus expectedStatus,
        bool expectedIrEligible)
    {
        var player = _fixture.Create<SleeperModels.Player>();
        player.InjuryStatus = injuryStatus;

        var result = _mapper.Map((_playerId, player));

        Assert.AreEqual(expectedStatus, result.InjuryStatus);
        Assert.AreEqual(expectedIrEligible, result.IsIrEligible);
    }
}
