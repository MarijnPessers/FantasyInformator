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
    private MapGeneratorArguments _arguments = null!;

    /// <summary>
    /// Sets the models assembly to the assembly of the test models, and makes arguments without explicit pairs.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _modelsAssembly = typeof(Player).Assembly;
        _arguments = CreateArguments([]);
    }

    /// <summary>
    /// Checks that a model that derives from the model base gets a Map method to PlayerDb and one back.
    /// </summary>
    [TestMethod]
    public void Find_ShouldGiveMapMethodBothWays_WhenModelDerivesFromModelBase()
    {
        var result = FindMapMethods();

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
        _arguments = CreateArguments(new() { [PlayerName] = SuperPlayer });

        var result = FindMapMethods();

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
        _arguments = CreateArguments(new() { [PlayerName] = SuperPlayer, ["Shop.Domain.Team"] = SuperPlayer });

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that a model base that is not in the models assembly throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenModelBaseIsMissing()
    {
        _arguments = _arguments with { ModelBaseClass = "Shop.Domain.Missing" };

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that arguments without a model base throw.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenModelBaseIsNotGiven()
    {
        _arguments = _arguments with { ModelBaseClass = null };

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that a model outside the namespace named after its assembly throws.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenModelIsOutsideAssemblyNamespace()
    {
        _modelsAssembly = typeof(Exception).Assembly;
        _arguments = _arguments with { ModelBaseClass = typeof(Exception).FullName };

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that an explicit pair of two classes with the same name throws.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenTwoClassesHaveTheSameName()
    {
        _arguments = CreateArguments(new() { ["Shop.Domain.Team"] = "Shop.Database.Team" });

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that a models assembly without a name throws.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrow_WhenModelsAssemblyHasNoName()
    {
        _modelsAssembly = new PlayerAssembly(null);

        _ = Assert.ThrowsExactly<MapGeneratorException>(FindMapMethods);
    }

    /// <summary>
    /// Checks that the other model of a model directly in the assembly's namespace is directly in its own namespace.
    /// </summary>
    [TestMethod]
    public void Find_ShouldAddNoSubNamespace_WhenModelIsDirectlyInAssemblyNamespace()
    {
        const string playerDb = "Shop.Database.Models.PlayerDb";
        _modelsAssembly = new PlayerAssembly(typeof(Player).Namespace);

        var result = FindMapMethods();

        Assert.AreSequenceEqual(
            [new MapMethod(PlayerName, playerDb), new MapMethod(playerDb, PlayerName)], [.. result], SequenceOrder.InAnyOrder);
    }

    private static MapGeneratorArguments CreateArguments(Dictionary<string, string> explicitPairs) =>
        new()
        {
            ModelsAssemblyPath = "Shop.Domain.dll",
            ModelBaseClass = typeof(ModelBase).FullName,
            Prefix = string.Empty,
            Suffix = "Db",
            OtherModelsNamespace = "Shop.Database.Models",
            ExtensionsNamespace = "Shop.Database",
            OutputFolder = "Generated",
            ExplicitPairs = explicitPairs,
        };

    /// <summary>
    /// Finds the Map methods for the fields _modelsAssembly and _arguments.
    /// </summary>
    private IReadOnlyList<MapMethod> FindMapMethods() =>
        MapMethods.Find(_modelsAssembly, _arguments);

    /// <summary>
    /// A stand-in for an assembly with the given name that holds only the model Player.
    /// </summary>
    private sealed class PlayerAssembly(string? assemblyName) : Assembly
    {
        /// <inheritdoc/>
        public override AssemblyName GetName() =>
            new() { Name = assemblyName };

        /// <inheritdoc/>
        public override Type? GetType(string name) =>
            typeof(Player).Assembly.GetType(name);

        /// <inheritdoc/>
        public override Type[] GetTypes() =>
            [typeof(Player)];
    }
}
