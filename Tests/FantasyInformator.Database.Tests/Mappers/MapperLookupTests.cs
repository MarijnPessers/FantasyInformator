using System.Reflection;
using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Domain;
using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Database.Tests.Mappers;

/// <summary>
/// Tests <see cref="MapperLookup"/> on the Database mappers, so a missing mapper fails a test instead of the first read
/// or save of its model.
/// </summary>
[TestClass]
public class MapperLookupTests
{
    private static readonly Type[] Models =
    [
        .. typeof(BaseEntity).Assembly.GetTypes()
            .Where(x => x is { IsClass: true, IsAbstract: false } && x.IsAssignableTo(typeof(BaseEntity))),
    ];

    private static readonly MethodInfo FindMethodInfo =
        typeof(MapperLookup).GetMethod(nameof(MapperLookup.Find), 2, [typeof(Assembly)])!;

    /// <summary>
    /// Checks that each model has exactly one mapper that copies its database model into it, such as PlayerDb into
    /// Player.
    /// </summary>
    [TestMethod]
    public void Find_ShouldFindOneMapper_WhenReadingAnyModel()
    {
        var modelsWithoutMapper = Models
            .Where(model => TryFindDatabaseModel(model) is { } databaseModel && !HasOneMapper(databaseModel, model))
            .Select(model => model.Name)
            .ToList();

        Assert.IsEmpty(modelsWithoutMapper, string.Join(", ", modelsWithoutMapper));
    }

    /// <summary>
    /// Checks that each model has exactly one mapper that copies it into its database model, such as Player into
    /// PlayerDb.
    /// </summary>
    [TestMethod]
    public void Find_ShouldFindOneMapper_WhenSavingAnyModel()
    {
        var modelsWithoutMapper = Models
            .Where(model => TryFindDatabaseModel(model) is { } databaseModel && !HasOneMapper(model, databaseModel))
            .Select(model => model.Name)
            .ToList();

        Assert.IsEmpty(modelsWithoutMapper, string.Join(", ", modelsWithoutMapper));
    }

    /// <summary>
    /// Checks that the mapper found for SeasonDb to Season copies every field, though SeasonMapper is a
    /// <c>Mapper&lt;Season, SeasonDb&gt;</c>.
    /// </summary>
    [TestMethod]
    public void Find_ShouldGiveMapperThatCopies_WhenModelsAreNamedInTurnedAroundOrder()
    {
        var season = SourceFactory.Create<SeasonDb>();

        var result = MapperLookup.Find<SeasonDb, Season>(typeof(EntityMapContext).Assembly).Map(season);

        MappedAssert.Equal(season, result);
    }

    /// <summary>
    /// Checks that Find throws a <see cref="MappingException"/> with both classes when no mapper copies a Season into a
    /// Player.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrowMappingException_WhenNoMapperCopiesBetweenModels()
    {
        var exception = Assert.ThrowsExactly<MappingException>(
            () => MapperLookup.Find<Season, Player>(typeof(EntityMapContext).Assembly));

        Assert.AreEqual(typeof(Season), exception.SourceType);
        Assert.AreEqual(typeof(Player), exception.TargetType);
    }

    // Returns null when a model has no single database model, so the tests skip it.
    private static Type? TryFindDatabaseModel(Type model)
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

    // Returns false instead of throwing, so a test lists every model without one mapper instead of stopping.
    private static bool HasOneMapper(Type sourceType, Type targetType)
    {
        try
        {
            _ = FindMethodInfo
                .MakeGenericMethod(sourceType, targetType)
                .CreateDelegate<Func<Assembly, IMapper>>()(typeof(EntityMapContext).Assembly);
            return true;
        }
        catch (MappingException)
        {
            return false;
        }
    }
}
