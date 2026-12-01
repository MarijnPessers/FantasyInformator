using FantasyInformator.Database.Models;
using FantasyInformator.Domain;

namespace FantasyInformator.Database.Tests.Models;

/// <summary>
/// Tests <see cref="DatabaseModelTypes"/>, so a missing database model fails a test instead of the first read or save
/// of its model.
/// </summary>
[TestClass]
public class DatabaseModelTypesTests
{
    private static readonly Type[] Models =
    [
        .. typeof(BaseEntity).Assembly.GetTypes()
            .Where(x => x is { IsClass: true, IsAbstract: false } && x.IsAssignableTo(typeof(BaseEntity))),
    ];

    /// <summary>
    /// Checks that each model has exactly one database model, such as PlayerDb for Player.
    /// </summary>
    [TestMethod]
    public void Find_ShouldFindOneDatabaseModel_WhenAnyModelIsGiven()
    {
        var modelsWithout = Models
            .Where(model => TryFind(model) is null)
            .Select(model => model.Name)
            .ToList();

        Assert.IsEmpty(modelsWithout, string.Join(", ", modelsWithout));
    }

    // Returns null instead of throwing, so the test lists every failing model instead of stopping.
    private static Type? TryFind(Type model)
    {
        try
        {
            return DatabaseModelTypes.Find(model);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
}
