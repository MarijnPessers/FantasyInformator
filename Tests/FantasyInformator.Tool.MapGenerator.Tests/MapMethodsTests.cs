using System.Reflection;
using FantasyInformator.Tool.MapGenerator.Tests.Models;

namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests <see cref="MapMethods"/>.
/// </summary>
[TestClass]
public class MapMethodsTests
{
    private const string PlayerDb = "Shop.Database.Models.Models.PlayerDb";
    private const string SuperPlayer = "Shop.Database.SuperPlayer";

    private static readonly string PlayerName = typeof(Player).FullName!;

    private Assembly _modelsAssembly = null!;

    /// <summary>
    /// Sets the models assembly to the assembly of the test models.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _modelsAssembly = typeof(Player).Assembly;

    /// <summary>
    /// Checks that a model that derives from the model base gets a Map method to PlayerDb and one back.
    /// </summary>
    [TestMethod]
    public void Find_ShouldGiveMapMethodBothWays_WhenModelDerivesFromModelBase()
    {
        var result = MapMethods.Find(_modelsAssembly, CreateArguments([]));

        Assert.AreSequenceEqual(
            [new MapMethod(PlayerName, PlayerDb), new MapMethod(PlayerDb, PlayerName)], [.. result], SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that the explicit pair from Player to SuperPlayer replaces the Map method from Player to PlayerDb, and
    /// keeps the one from PlayerDb to Player.
    /// </summary>
    [TestMethod]
    public void Find_ShouldUseExplicitPair_WhenPairIsGivenForModel()
    {
        var result = MapMethods.Find(_modelsAssembly, CreateArguments(new() { [PlayerName] = SuperPlayer }));

        Assert.AreSequenceEqual(
            [
                new MapMethod(PlayerName, SuperPlayer),
                new MapMethod(SuperPlayer, PlayerName),
                new MapMethod(PlayerDb, PlayerName),
            ], [.. result], SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that SuperPlayer in two explicit pairs throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenClassIsInTwoExplicitPairs()
    {
        var arguments = CreateArguments(new() { [PlayerName] = SuperPlayer, ["Shop.Domain.Team"] = SuperPlayer });

        _ = Assert.ThrowsExactly<MapGeneratorException>(() => MapMethods.Find(_modelsAssembly, arguments));
    }

    /// <summary>
    /// Checks that a model base that is not in the models assembly throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenModelBaseIsMissing()
    {
        var arguments = CreateArguments([]) with { ModelBaseClass = "Shop.Domain.Missing" };

        _ = Assert.ThrowsExactly<MapGeneratorException>(() => MapMethods.Find(_modelsAssembly, arguments));
    }

    private static MapGeneratorArguments CreateArguments(Dictionary<string, string> explicitPairs) =>
        new()
        {
            ModelsAssemblyPath = "Shop.Domain.dll",
            ModelBaseClass = typeof(ModelBase).FullName!,
            Prefix = string.Empty,
            Suffix = "Db",
            OtherModelsNamespace = "Shop.Database.Models",
            ExtensionsNamespace = "Shop.Database",
            OutputFolder = "Generated",
            ExplicitPairs = explicitPairs,
        };
}
