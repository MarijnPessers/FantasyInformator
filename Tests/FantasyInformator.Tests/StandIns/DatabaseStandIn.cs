using System.Data.Common;
using System.Transactions;
using FantasyInformator.Database.Context;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// An in-memory database that can give an error on a read or a save.
/// </summary>
public sealed class DatabaseStandIn : IDbContextFactory<FantasyInformatorDbContext>
{
    private const string DatabaseModelSuffix = "Db";

    private readonly DbContextOptions<FantasyInformatorDbContext> _options =
        new DbContextOptionsBuilder<FantasyInformatorDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private readonly HashSet<string> _databaseModelsWithFailingRead = [];
    private readonly HashSet<string> _databaseModelsWithFailingSave = [];
    private readonly List<string> _savedExternalIds = [];

    /// <summary>
    /// Makes a new database that holds only the seeds, such as the NFL teams.
    /// </summary>
    public DatabaseStandIn()
    {
        using var context = CreateDbContext();
        _ = context.Database.EnsureCreated();
    }

    /// <summary>
    /// Joins the transaction around each save.
    /// </summary>
    public TransactionListener? TransactionListener { get; set; }

    /// <summary>
    /// The field ExternalId of every database model in a save, failed saves included.
    /// </summary>
    public IReadOnlyList<string> SavedExternalIds => _savedExternalIds;

    /// <inheritdoc/>
    public FantasyInformatorDbContext CreateDbContext() => new StandInContext(_options, this);

    /// <summary>
    /// Adds a season with this year.
    /// </summary>
    public void AddSeason(int year)
    {
        using var context = CreateDbContext();
        var databaseModelType = context.Model.GetEntityTypes()
            .Single(table => table.ClrType.Name == GetDatabaseModelName<Season>())
            .ClrType;
        var season = context.Add(Activator.CreateInstance(databaseModelType)!);
        season.Property(nameof(Season.Year)).CurrentValue = year;
        _ = context.SaveChanges();
    }

    /// <summary>
    /// Makes every read of the table of a model give an error.
    /// </summary>
    public void MakeReadFail<TModel>() => _ = _databaseModelsWithFailingRead.Add(GetDatabaseModelName<TModel>());

    /// <summary>
    /// Makes every save in the table of a model give an error.
    /// </summary>
    public void MakeSaveFail<TModel>() => _ = _databaseModelsWithFailingSave.Add(GetDatabaseModelName<TModel>());

    /// <summary>
    /// Makes the saves in the table of a model work again.
    /// </summary>
    public void MakeSaveWork<TModel>() => _ = _databaseModelsWithFailingSave.Remove(GetDatabaseModelName<TModel>());

    /// <summary>
    /// Empties the list SavedExternalIds.
    /// </summary>
    public void ForgetSavedExternalIds() => _savedExternalIds.Clear();

    /// <summary>
    /// Returns the name of the database model of a model.
    /// </summary>
    private static string GetDatabaseModelName<TModel>() => $"{typeof(TModel).Name}{DatabaseModelSuffix}";

    /// <summary>
    /// Throws when a read of this database model must fail.
    /// </summary>
    private void ThrowWhenReadMustFail(Type databaseModelType)
    {
        if (_databaseModelsWithFailingRead.Contains(databaseModelType.Name))
        {
            throw new StandInDbException("TestReadFailure");
        }
    }

    /// <summary>
    /// Joins the transaction, remembers what is saved, and throws when the save must fail.
    /// </summary>
    private void HandleSave(ChangeTracker changeTracker)
    {
        TransactionListener?.Join(Transaction.Current);

        List<EntityEntry> savedEntries =
        [
            .. changeTracker.Entries()
                .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted),
        ];
        _savedExternalIds.AddRange(savedEntries.Select(FindExternalId).OfType<string>());

        if (savedEntries.Exists(entry => _databaseModelsWithFailingSave.Contains(entry.Metadata.ClrType.Name)))
        {
            throw new DbUpdateException("TestSaveFailure");
        }
    }

    /// <summary>
    /// Returns the field ExternalId of a database model, or null when it has none.
    /// </summary>
    private static string? FindExternalId(EntityEntry entry) =>
        entry.Metadata.FindProperty(nameof(Player.ExternalId)) is not null
            ? entry.Property(nameof(Player.ExternalId)).CurrentValue as string
            : null;

    /// <summary>
    /// The real database context, which first asks the stand-in whether a read or save must fail.
    /// </summary>
    private sealed class StandInContext(
        DbContextOptions<FantasyInformatorDbContext> options,
        DatabaseStandIn databaseStandIn) : FantasyInformatorDbContext(options)
    {
        /// <inheritdoc/>
        public override DbSet<TEntity> Set<TEntity>()
        {
            databaseStandIn.ThrowWhenReadMustFail(typeof(TEntity));

            return base.Set<TEntity>();
        }

        /// <inheritdoc/>
        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            databaseStandIn.HandleSave(ChangeTracker);

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }

    /// <summary>
    /// The error of a failing read.
    /// </summary>
    private sealed class StandInDbException(string message) : DbException(message);
}
