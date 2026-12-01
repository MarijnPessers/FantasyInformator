using FantasyInformator.Database.Models.Administration;
using FantasyInformator.Database.Schema.Definitions;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Schema;

/// <summary>
/// The tables of the Administration group.
/// </summary>
public static class AdministrationSchema
{
    /// <summary>
    /// Sets the key and column sizes of the Administration tables in <paramref name="modelBuilder"/>.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<LastSleeperCallDb>(lastSleeperCall =>
        {
            _ = lastSleeperCall.HasKey(x => x.CallName);
            _ = lastSleeperCall.Property(x => x.CallName).HasMaxLength(ColumnSizes.CallName);
        });
}
