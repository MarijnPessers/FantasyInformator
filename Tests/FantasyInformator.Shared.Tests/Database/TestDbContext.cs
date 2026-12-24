using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Shared.Tests.Database;

/// <summary>
/// An in-memory database with countries, cities and streets. A street refers to its city, and the unique key of a city
/// refers to its country.
/// </summary>
/// <param name="databaseName">Contexts with the same name share their data.</param>
public sealed class TestDbContext(string databaseName) : DbContext
{
    /// <inheritdoc/>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        _ = optionsBuilder.UseInMemoryDatabase(databaseName);

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<TestCountryDb>()
            .HasIndex(country => country.Code)
            .IsUnique();

        _ = modelBuilder.Entity<TestCityDb>()
            .HasIndex(city => new { city.CountryId, city.Name })
            .IsUnique();
        _ = modelBuilder.Entity<TestCityDb>()
            .HasOne<TestCountryDb>()
            .WithMany()
            .HasForeignKey(city => city.CountryId);

        _ = modelBuilder.Entity<TestStreetDb>()
            .HasIndex(street => street.Name)
            .IsUnique();
        _ = modelBuilder.Entity<TestStreetDb>()
            .HasOne<TestCityDb>()
            .WithMany()
            .HasForeignKey(street => street.CityId);
    }

    /// <summary>
    /// A country, whose unique key is Code.
    /// </summary>
    public sealed class TestCountryDb
    {
        public required Guid Id { get; set; }

        public required string Code { get; set; }

        public required string Name { get; set; }
    }

    /// <summary>
    /// A city, whose unique key is a combined key of CountryId and Name.
    /// </summary>
    public sealed class TestCityDb
    {
        public required Guid Id { get; set; }

        public required Guid CountryId { get; set; }

        public required string Name { get; set; }
    }

    /// <summary>
    /// A street, whose unique key is Name.
    /// </summary>
    public sealed class TestStreetDb
    {
        public required Guid Id { get; set; }

        public required Guid CityId { get; set; }

        public required string Name { get; set; }
    }
}
