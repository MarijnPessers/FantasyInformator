using AutoFixture;
using FantasyInformator.Shared.Database;
using FantasyInformator.Shared.Database.Helpers;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace FantasyInformator.Shared.Tests.Database;

/// <summary>
/// Tests <see cref="BaseDatabaseReadService"/> with an in-memory database of countries, cities and streets.
/// </summary>
[TestClass]
public sealed class BaseDatabaseReadServiceTests(TestContext testContext)
{
    private const int CityCount = 3;

    private string _databaseName = null!;
    private TestReadService _service = null!;

    /// <summary>
    /// Makes the service with a new in-memory database for each test, so the tests never see each other's data.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _databaseName = Guid.NewGuid().ToString();
        _service = new TestReadService(_databaseName, Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Checks that a street gets the Id of each city by its CountryId and Name, and of the country by its Code.
    /// </summary>
    [TestMethod]
    public async Task GetKeyMappingsAsync_ShouldReturnIdsOfCitiesAndTheirCountry_WhenAStreetRefersToACity()
    {
        var country = CreateCountry();
        var cities = CreateCities(country.Id);
        await AddAsync([country, .. cities]);

        var keyMappings = await _service.GetKeyMappingsAsync<TestDbContext.TestStreetDb>(testContext.CancellationToken);

        Assert.IsNotNull(keyMappings);
        Assert.HasCount(2, keyMappings);
        Assert.AreEqual(country.Id, keyMappings[typeof(TestDbContext.TestCountryDb)][country.Code]);

        var cityIds = keyMappings[typeof(TestDbContext.TestCityDb)];
        Assert.HasCount(CityCount, cityIds);
        foreach (var city in cities)
        {
            Assert.AreEqual(city.Id, cityIds[UniqueKeyHelper.ConcatenateFields([country.Id, city.Name])]);
        }
    }

    /// <summary>
    /// Checks that no tables are returned for a country, because it refers to no other table.
    /// </summary>
    [TestMethod]
    public async Task GetKeyMappingsAsync_ShouldReturnNoTables_WhenTheTableHasNoForeignKeys()
    {
        var keyMappings =
            await _service.GetKeyMappingsAsync<TestDbContext.TestCountryDb>(testContext.CancellationToken);

        Assert.IsNotNull(keyMappings);
        Assert.IsEmpty(keyMappings);
    }

    /// <summary>
    /// Checks that an <see cref="InvalidOperationException"/> is thrown when the class has no table.
    /// </summary>
    [TestMethod]
    public async Task GetKeyMappingsAsync_ShouldThrowInvalidOperationException_WhenTheClassHasNoTable() =>
        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => _service.GetKeyMappingsAsync<string>(testContext.CancellationToken));

    /// <summary>
    /// Returns a country with made-up values.
    /// </summary>
    private static TestDbContext.TestCountryDb CreateCountry() =>
        new Fixture().Create<TestDbContext.TestCountryDb>();

    /// <summary>
    /// Returns three cities of one country, each with its own name.
    /// </summary>
    private static List<TestDbContext.TestCityDb> CreateCities(Guid countryId) =>
    [
        .. new Fixture()
            .Build<TestDbContext.TestCityDb>()
            .With(city => city.CountryId, countryId)
            .CreateMany(CityCount),
    ];

    /// <summary>
    /// Adds database models straight into the database.
    /// </summary>
    private async Task AddAsync(IEnumerable<object> databaseModels)
    {
        await using var context = new TestDbContext(_databaseName);

        context.AddRange(databaseModels);

        _ = await context.SaveChangesAsync(testContext.CancellationToken);
    }

    /// <summary>
    /// A read service that reads from the in-memory database.
    /// </summary>
    private sealed class TestReadService(string databaseName, INoticeBoard noticeBoard)
        : BaseDatabaseReadService(noticeBoard)
    {
        /// <inheritdoc/>
        protected override Task<DbContext> CreateContextAsync(CancellationToken cancellationToken) =>
            Task.FromResult<DbContext>(new TestDbContext(databaseName));
    }
}
