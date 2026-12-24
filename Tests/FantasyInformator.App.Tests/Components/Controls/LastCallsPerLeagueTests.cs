using Bunit;
using FantasyInformator.App.Components.Controls;
using FantasyInformator.App.ExternalData;

namespace FantasyInformator.App.Tests.Components.Controls;

/// <summary>
/// Tests <see cref="LastCallsPerLeague"/>.
/// </summary>
[TestClass]
public class LastCallsPerLeagueTests
{
    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _context = new BunitContext();

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that each last call shows its league, time and age.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowEachLastCall_WhenLastCallsAreGiven()
    {
        var calledAtUtc = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        List<LastCall> lastCalls =
        [
            new("TestLeague1", calledAtUtc, TimeSpan.FromHours(1), CanReload: false),
            new("TestLeague2", calledAtUtc.AddDays(-1), TimeSpan.FromDays(1), CanReload: true),
            new("TestLeague3", calledAtUtc.AddDays(-2), TimeSpan.FromDays(2), CanReload: true),
        ];

        var component = _context.Render<LastCallsPerLeague>(x => x.Add(y => y.LastCalls, lastCalls));

        var lines = component.FindAll("tbody tr").Select(x => x.TextContent).ToList();
        Assert.HasCount(3, lines);

        foreach (var (index, lastCall) in lastCalls.Index())
        {
            Assert.Contains(lastCall.LeagueInstanceExternalId, lines[index]);
            Assert.Contains(lastCall.ReceivedText, lines[index]);
            Assert.Contains(lastCall.AgeText, lines[index]);
        }
    }
}
