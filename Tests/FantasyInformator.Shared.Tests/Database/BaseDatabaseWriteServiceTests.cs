using AutoFixture;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace FantasyInformator.Shared.Tests.Database;

/// <summary>
/// Tests <see cref="BaseDatabaseWriteService"/> by saving countries in an in-memory database, with a service that sets
/// nothing besides the fields of a country.
/// </summary>
[TestClass]
public sealed class BaseDatabaseWriteServiceTests(TestContext testContext)
{
    private Fixture _fixture = null!;
    private string _databaseName = null!;
    private TestWriteService _service = null!;

    /// <summary>
    /// Makes the service with a new in-memory database for each test, so the tests never see each other's countries.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _databaseName = Guid.NewGuid().ToString();
        _service = new TestWriteService(_databaseName, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Checks that a country to add is saved with its own fields.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldAddTheCountryWithItsOwnFields_WhenToAdd()
    {
        var country = _fixture.Create<TestDbContext.TestCountryDb>();

        var result = await _service.SaveAllAsync([country], [], [], testContext.CancellationToken);

        Assert.IsTrue(result);
        var saved = await GetOnlyCountryAsync();
        Assert.AreEqual(country.Id, saved.Id);
        Assert.AreEqual(country.Code, saved.Code);
        Assert.AreEqual(country.Name, saved.Name);
    }

    /// <summary>
    /// Checks that a country to update gets its new name.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldUpdateTheName_WhenToUpdate()
    {
        var country = _fixture.Create<TestDbContext.TestCountryDb>();
        _ = await _service.SaveAllAsync([country], [], [], testContext.CancellationToken);
        country.Name = "TestNewName";

        var result = await _service.SaveAllAsync([], [country], [], testContext.CancellationToken);

        Assert.IsTrue(result);
        var saved = await GetOnlyCountryAsync();
        Assert.AreEqual(country.Id, saved.Id);
        Assert.AreEqual("TestNewName", saved.Name);
    }

    /// <summary>
    /// Checks that an <see cref="InvalidOperationException"/> is thrown when the class has no table.
    /// </summary>
    [TestMethod]
    public async Task SaveAllAsync_ShouldThrowInvalidOperationException_WhenTheClassHasNoTable() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => _service.SaveAllAsync(["TestText"], [], [], testContext.CancellationToken));

    /// <summary>
    /// Returns the country in the database, and throws when there isn't exactly one.
    /// </summary>
    private async Task<TestDbContext.TestCountryDb> GetOnlyCountryAsync()
    {
        await using var context = new TestDbContext(_databaseName);

        return await context.Set<TestDbContext.TestCountryDb>().SingleAsync(testContext.CancellationToken);
    }

    /// <summary>
    /// A write service that saves to the in-memory database and sets nothing besides the fields of a database model.
    /// </summary>
    private sealed class TestWriteService(string databaseName, INoticeBoard noticeBoard)
        : BaseDatabaseWriteService(noticeBoard)
    {
        /// <inheritdoc/>
        protected override Task<DbContext> CreateContextAsync(CancellationToken cancellationToken) =>
            Task.FromResult<DbContext>(new TestDbContext(databaseName));
    }
}
