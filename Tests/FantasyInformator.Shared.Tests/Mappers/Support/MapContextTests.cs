using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Shared.Tests.Mappers.Support;

/// <summary>
/// Tests <see cref="MapContext"/> with a team and its players, which refer back to their team.
/// </summary>
[TestClass]
public sealed class MapContextTests
{
    private static readonly string[] PlayerNames = ["TestFirstPlayer", "TestSecondPlayer", "TestThirdPlayer"];

    /// <summary>
    /// Checks that each copied player refers to the one copy of the team.
    /// </summary>
    [TestMethod]
    public void Map_ShouldGiveEachPlayerTheSameTeamCopy_WhenPlayersReferBackToTheirTeam()
    {
        var team = new TestTeam { Name = "TestTeamName" };
        team.Players.AddRange(PlayerNames.Select(name => new TestPlayer { Name = name, Team = team }));

        var teamCopy = new TestTeamMapper().Map(team);

        Assert.AreSequenceEqual(PlayerNames, teamCopy.Players.Select(player => player.Name).ToList());
        foreach (var player in teamCopy.Players)
        {
            Assert.AreSame(teamCopy, player.Team);
        }
    }

    /// <summary>
    /// Checks that a <see cref="MappingException"/> with both classes and the property is thrown when the original
    /// doesn't have a navigation property of the copy.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrowMappingException_WhenTheOriginalHasNoPlayers()
    {
        var context = new TestMapContext();

        var exception = Assert.ThrowsExactly<MappingException>(
            () => context.Map(new object(), _ => new TestTeamCopy { Name = "TestTeamName" }));

        Assert.AreEqual(typeof(object), exception.SourceType);
        Assert.AreEqual(typeof(TestTeamCopy), exception.TargetType);
        Assert.AreEqual(nameof(TestTeamCopy.Players), exception.PropertyName);
    }

    /// <summary>
    /// A team with its players.
    /// </summary>
    public sealed class TestTeam
    {
        public required string Name { get; init; }

        public List<TestPlayer> Players { get; init; } = [];
    }

    /// <summary>
    /// A player with its team.
    /// </summary>
    public sealed class TestPlayer
    {
        public required string Name { get; init; }

        public TestTeam? Team { get; init; }
    }

    /// <summary>
    /// The copy of a <see cref="TestTeam"/>.
    /// </summary>
    public sealed class TestTeamCopy
    {
        public required string Name { get; init; }

        public List<TestPlayerCopy> Players { get; init; } = [];
    }

    /// <summary>
    /// The copy of a <see cref="TestPlayer"/>.
    /// </summary>
    public sealed class TestPlayerCopy
    {
        public required string Name { get; init; }

        public TestTeamCopy? Team { get; init; }
    }

    /// <summary>
    /// Copies the name between a team and its copy.
    /// </summary>
    public sealed class TestTeamMapper : Mapper<TestTeam, TestTeamCopy>
    {
        /// <inheritdoc/>
        protected override MapContext CreateContext() => new TestMapContext();

        /// <inheritdoc/>
        protected override TestTeam Map(TestTeamCopy source, MapContext context) =>
            new() { Name = source.Name };

        /// <inheritdoc/>
        protected override TestTeamCopy Map(TestTeam source, MapContext context) =>
            new() { Name = source.Name };
    }

    /// <summary>
    /// Copies the name between a player and its copy.
    /// </summary>
    public sealed class TestPlayerMapper : Mapper<TestPlayer, TestPlayerCopy>
    {
        /// <inheritdoc/>
        protected override MapContext CreateContext() => new TestMapContext();

        /// <inheritdoc/>
        protected override TestPlayer Map(TestPlayerCopy source, MapContext context) =>
            new() { Name = source.Name };

        /// <inheritdoc/>
        protected override TestPlayerCopy Map(TestPlayer source, MapContext context) =>
            new() { Name = source.Name };
    }

    /// <summary>
    /// A context in which the team and the players are the navigation properties.
    /// </summary>
    public sealed class TestMapContext : MapContext
    {
        /// <inheritdoc/>
        protected override bool IsNavigationProperty(Type type) =>
            type == typeof(TestTeamCopy) || type == typeof(TestPlayerCopy);
    }
}
