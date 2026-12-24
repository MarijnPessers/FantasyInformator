using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.FantasyTeams;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Services;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.Database.Tests.Services;

/// <summary>
/// Tests the comparing of database models, with players, fantasy teams, games and their NFL teams.
/// </summary>
[TestClass]
public sealed class DatabaseModelComparerTests
{
    private const string FirstExternalId = "TestFirstExternalId";
    private const string SecondExternalId = "TestSecondExternalId";
    private const string ThirdExternalId = "TestThirdExternalId";
    private const string NflTeamInDatabase = "TestNflTeamInDatabase";
    private const string FirstMissingNflTeam = "TestFirstMissingNflTeam";
    private const string SecondMissingNflTeam = "TestSecondMissingNflTeam";

    private static readonly DateTime MondayUtc = new(2026, 11, 16, 9, 0, 0, DateTimeKind.Utc);

    private ServiceProvider _services = null!;
    private INoticeBoard _noticeBoard = null!;
    private DatabaseModelComparer _comparer = null!;

    /// <summary>
    /// Makes the comparer with an in-memory database and a stand-in for the notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        var databaseName = Guid.NewGuid().ToString();

        _services = new ServiceCollection()
            .AddDbContextFactory<FantasyInformatorDbContext>(options => options.UseInMemoryDatabase(databaseName))
            .BuildServiceProvider();
        _noticeBoard = Substitute.For<INoticeBoard>();
        _comparer = new DatabaseModelComparer(
            _services.GetRequiredService<IDbContextFactory<FantasyInformatorDbContext>>(),
            _noticeBoard);
    }

    /// <summary>
    /// Disposes the service provider.
    /// </summary>
    [TestCleanup]
    public void Cleanup() =>
        _services.Dispose();

    /// <summary>
    /// Checks that each player is found under its ExternalId.
    /// </summary>
    [TestMethod]
    public void CreateExistingDatabaseModelLookup_ShouldHoldEachPlayerUnderItsExternalId_WhenPlayersAreGiven()
    {
        var firstPlayer = CreatePlayerDb(FirstExternalId);
        var secondPlayer = CreatePlayerDb(SecondExternalId);
        var thirdPlayer = CreatePlayerDb(ThirdExternalId);
        List<PlayerDb> players = [firstPlayer, secondPlayer, thirdPlayer];

        var result = _comparer.CreateExistingDatabaseModelLookup(players);

        Assert.HasCount(3, result);
        Assert.AreSame(firstPlayer, result[FirstExternalId]);
        Assert.AreSame(secondPlayer, result[SecondExternalId]);
        Assert.AreSame(thirdPlayer, result[ThirdExternalId]);
    }

    /// <summary>
    /// Checks that the existing player with the same ExternalId is returned.
    /// </summary>
    [TestMethod]
    public void FindMatchingDatabaseModel_ShouldReturnTheExistingPlayer_WhenTheExternalIdIsTheSame()
    {
        var existingPlayer = CreatePlayerDb(FirstExternalId);
        List<PlayerDb> existingPlayers = [existingPlayer, CreatePlayerDb(SecondExternalId)];
        var existingPlayersByUniqueKey = _comparer.CreateExistingDatabaseModelLookup(existingPlayers);

        var result = _comparer.FindMatchingDatabaseModel(CreatePlayerDb(FirstExternalId), existingPlayersByUniqueKey);

        Assert.AreSame(existingPlayer, result);
    }

    /// <summary>
    /// Checks that null is returned when no existing player has the ExternalId.
    /// </summary>
    [TestMethod]
    public void FindMatchingDatabaseModel_ShouldReturnNull_WhenNoPlayerHasTheExternalId()
    {
        List<PlayerDb> existingPlayers = [CreatePlayerDb(FirstExternalId)];
        var existingPlayersByUniqueKey = _comparer.CreateExistingDatabaseModelLookup(existingPlayers);

        var result = _comparer.FindMatchingDatabaseModel(CreatePlayerDb(SecondExternalId), existingPlayersByUniqueKey);

        Assert.IsNull(result);
    }

    /// <summary>
    /// Checks that a fantasy team is found by its combined key of LeagueInstanceId and ExternalId.
    /// </summary>
    [TestMethod]
    public void FindMatchingDatabaseModel_ShouldReturnTheExistingFantasyTeam_WhenBothFieldsOfTheUniqueKeyAreTheSame()
    {
        var leagueInstanceId = Guid.NewGuid();
        var existingFantasyTeam = CreateFantasyTeamDb(leagueInstanceId, FirstExternalId);
        List<FantasyTeamDb> existingFantasyTeams =
        [
            CreateFantasyTeamDb(Guid.NewGuid(), FirstExternalId),
            CreateFantasyTeamDb(leagueInstanceId, SecondExternalId),
            existingFantasyTeam,
        ];
        var existingFantasyTeamsByUniqueKey = _comparer.CreateExistingDatabaseModelLookup(existingFantasyTeams);

        var result = _comparer.FindMatchingDatabaseModel(
            CreateFantasyTeamDb(leagueInstanceId, FirstExternalId),
            existingFantasyTeamsByUniqueKey);

        Assert.AreSame(existingFantasyTeam, result);
    }

    /// <summary>
    /// Checks that the Id, CreatedUtc and UpdatedUtc are not compared.
    /// </summary>
    [TestMethod]
    public void HasSameValues_ShouldReturnTrue_WhenOnlyTheIdAndTheTimesDiffer()
    {
        var player = CreatePlayerDb(FirstExternalId);
        var otherPlayer = CreatePlayerDb(FirstExternalId);
        otherPlayer.CreatedUtc = MondayUtc;
        otherPlayer.UpdatedUtc = MondayUtc;

        var result = _comparer.HasSameValues(player, otherPlayer);

        Assert.AreNotEqual(player.Id, otherPlayer.Id);
        Assert.IsTrue(result);
    }

    /// <summary>
    /// Checks that players with a different Name don't have the same values.
    /// </summary>
    [TestMethod]
    public void HasSameValues_ShouldReturnFalse_WhenTheNameDiffers()
    {
        var player = CreatePlayerDb(FirstExternalId);
        var otherPlayer = CreatePlayerDb(FirstExternalId);
        otherPlayer.Name = "TestOtherName";

        var result = _comparer.HasSameValues(player, otherPlayer);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that players with a different CurrentNflTeamId don't have the same values.
    /// </summary>
    [TestMethod]
    public void HasSameValues_ShouldReturnFalse_WhenTheNflTeamDiffers()
    {
        var player = CreatePlayerDb(FirstExternalId);
        var otherPlayer = CreatePlayerDb(FirstExternalId);
        player.CurrentNflTeamId = Guid.NewGuid();
        otherPlayer.CurrentNflTeamId = Guid.NewGuid();

        var result = _comparer.HasSameValues(player, otherPlayer);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Checks that true is returned and no notice is pinned when the NFL team of each player is in the database.
    /// </summary>
    [TestMethod]
    public void ValidateForeignKeys_ShouldReturnTrueAndPinNothing_WhenEveryNflTeamIsInTheDatabase()
    {
        List<PlayerDb> players =
        [
            CreatePlayerDb(FirstExternalId, NflTeamInDatabase),
            CreatePlayerDb(SecondExternalId, NflTeamInDatabase),
        ];

        var result = _comparer.ValidateForeignKeys(players, CreateKeyMappings());

        Assert.IsTrue(result);
        _noticeBoard.DidNotReceiveWithAnyArgs().Pin(default!);
    }

    /// <summary>
    /// Checks that true is returned and no notice is pinned when a player has no NFL team.
    /// </summary>
    [TestMethod]
    public void ValidateForeignKeys_ShouldReturnTrueAndPinNothing_WhenAPlayerHasNoNflTeam()
    {
        List<PlayerDb> players = [CreatePlayerDb(FirstExternalId)];

        var result = _comparer.ValidateForeignKeys(players, CreateKeyMappings());

        Assert.IsTrue(result);
        _noticeBoard.DidNotReceiveWithAnyArgs().Pin(default!);
    }

    /// <summary>
    /// Checks that false is returned and an Error notice names the missing NFL team once.
    /// </summary>
    [TestMethod]
    public void ValidateForeignKeys_ShouldReturnFalseAndPinError_WhenAnNflTeamIsNotInTheDatabase()
    {
        List<PlayerDb> players =
        [
            CreatePlayerDb(FirstExternalId, NflTeamInDatabase),
            CreatePlayerDb(SecondExternalId, FirstMissingNflTeam),
            CreatePlayerDb(ThirdExternalId, FirstMissingNflTeam),
        ];

        var result = _comparer.ValidateForeignKeys(players, CreateKeyMappings());

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            notice.Severity == NoticeLevel.Error
            && IsNamedOnce(notice, FirstMissingNflTeam)
            && !notice.Message.Contains(NflTeamInDatabase, StringComparison.Ordinal)));
    }

    /// <summary>
    /// Checks that the notice names both the home and the away team of a game when both are missing.
    /// </summary>
    [TestMethod]
    public void ValidateForeignKeys_ShouldNameBothNflTeams_WhenTheHomeAndAwayTeamAreNotInTheDatabase()
    {
        List<GameDb> games = [CreateGameDb(FirstExternalId, FirstMissingNflTeam, SecondMissingNflTeam)];

        var result = _comparer.ValidateForeignKeys(games, CreateKeyMappings());

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice =>
            IsNamedOnce(notice, FirstMissingNflTeam) && IsNamedOnce(notice, SecondMissingNflTeam)));
    }

    /// <summary>
    /// Checks that the notice names a missing NFL team once when it is the home team of one game and the away team of
    /// another.
    /// </summary>
    [TestMethod]
    public void ValidateForeignKeys_ShouldNameTheNflTeamOnce_WhenItIsMissingAsHomeAndAsAwayTeam()
    {
        List<GameDb> games =
        [
            CreateGameDb(FirstExternalId, FirstMissingNflTeam, NflTeamInDatabase),
            CreateGameDb(SecondExternalId, NflTeamInDatabase, FirstMissingNflTeam),
        ];

        var result = _comparer.ValidateForeignKeys(games, CreateKeyMappings());

        Assert.IsFalse(result);
        _noticeBoard.Received(1).Pin(Arg.Is<Notice>(notice => IsNamedOnce(notice, FirstMissingNflTeam)));
    }

    /// <summary>
    /// Returns a player with a new Id, and with an NFL team when one is given.
    /// </summary>
    private static PlayerDb CreatePlayerDb(string externalId, string? nflTeamExternalId = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            ExternalId = externalId,
            Name = "TestPlayer",
            CurrentNflTeam = nflTeamExternalId is null ? null : CreateNflTeamDb(nflTeamExternalId),
        };

    /// <summary>
    /// Returns a fantasy team with a new Id.
    /// </summary>
    private static FantasyTeamDb CreateFantasyTeamDb(Guid leagueInstanceId, string externalId) =>
        new()
        {
            Id = Guid.NewGuid(),
            LeagueInstanceId = leagueInstanceId,
            ExternalId = externalId,
            Name = "TestFantasyTeam",
        };

    /// <summary>
    /// Returns the key mapping of the one NFL team in the database.
    /// </summary>
    private static Dictionary<Type, IReadOnlyDictionary<string, Guid>> CreateKeyMappings() =>
        new()
        {
            [typeof(NflTeamDb)] = new Dictionary<string, Guid> { [NflTeamInDatabase] = Guid.NewGuid() },
        };

    /// <summary>
    /// Returns whether the message of the notice holds the name exactly once.
    /// </summary>
    private static bool IsNamedOnce(Notice notice, string name) =>
        notice.Message.Split(name).Length == 2;

    /// <summary>
    /// Returns a game with a new Id between two NFL teams.
    /// </summary>
    private static GameDb CreateGameDb(string externalId, string homeNflTeamExternalId, string awayNflTeamExternalId) =>
        new()
        {
            Id = Guid.NewGuid(),
            ExternalId = externalId,
            HomeNflTeam = CreateNflTeamDb(homeNflTeamExternalId),
            AwayNflTeam = CreateNflTeamDb(awayNflTeamExternalId),
        };

    /// <summary>
    /// Returns an NFL team with a new Id.
    /// </summary>
    private static NflTeamDb CreateNflTeamDb(string externalId) =>
        new() { Id = Guid.NewGuid(), ExternalId = externalId, Name = "TestNflTeam" };
}
