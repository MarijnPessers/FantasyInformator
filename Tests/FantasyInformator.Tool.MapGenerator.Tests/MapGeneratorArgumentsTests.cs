namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests <see cref="MapGeneratorArguments"/>.
/// </summary>
[TestClass]
public class MapGeneratorArgumentsTests
{
    private List<string> _args = null!;

    /// <summary>
    /// Makes the required arguments, with the suffix Db and no prefix.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _args =
        [
            MapGeneratorArguments.ModelsName, "Shop.Domain.dll",
            MapGeneratorArguments.ModelBaseName, "Shop.Domain.BaseEntity",
            MapGeneratorArguments.SuffixName, "Db",
            MapGeneratorArguments.OtherModelsNamespaceName, "Shop.Database.Models",
            MapGeneratorArguments.ExtensionsNamespaceName, "Shop.Database",
            MapGeneratorArguments.OutputName, "Generated",
        ];

    /// <summary>
    /// Checks that every given value is read, the prefix becomes empty and there are no explicit pairs.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldReadEveryValue_WhenRequiredArgumentsAreGiven()
    {
        var result = ParseArguments();

        Assert.AreEqual("Shop.Domain.dll", result.ModelsAssemblyPath);
        Assert.AreEqual("Shop.Domain.BaseEntity", result.ModelBaseClass);
        Assert.AreEqual(string.Empty, result.Prefix);
        Assert.AreEqual("Db", result.Suffix);
        Assert.AreEqual("Shop.Database.Models", result.OtherModelsNamespace);
        Assert.AreEqual("Shop.Database", result.ExtensionsNamespace);
        Assert.AreEqual("Generated", result.OutputFolder);
        Assert.IsEmpty(result.ExplicitPairs);
    }

    /// <summary>
    /// Checks that the pair Shop.Domain.Player=Shop.Database.SuperPlayer is read as an explicit pair.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldReadExplicitPair_WhenPairIsGiven()
    {
        _args.AddRange([MapGeneratorArguments.PairName, "Shop.Domain.Player=Shop.Database.SuperPlayer"]);

        var result = ParseArguments();

        Assert.AreEqual("Shop.Database.SuperPlayer", result.ExplicitPairs["Shop.Domain.Player"]);
    }

    /// <summary>
    /// Checks that only a suffix throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenRequiredArgumentIsMissing()
    {
        _args = [MapGeneratorArguments.SuffixName, "Db"];

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that a pair without = throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenPairHasNoEqualsSign()
    {
        _args.AddRange([MapGeneratorArguments.PairName, "Shop.Domain.Player"]);

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that the unknown argument --colour throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenArgumentIsUnknown()
    {
        _args.AddRange(["--colour", "Blue"]);

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that a lookup class without models is read, and leaves the models, model base and other models namespace
    /// null.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldReadLookupPathWithoutModels_WhenOnlyLookupIsGiven()
    {
        _args =
        [
            MapGeneratorArguments.LookupName, "Mappers/ShopMapLookup.cs",
            MapGeneratorArguments.ExtensionsNamespaceName, "Shop.Service",
            MapGeneratorArguments.OutputName, "Generated",
        ];

        var result = ParseArguments();

        Assert.AreEqual("Mappers/ShopMapLookup.cs", result.LookupPath);
        Assert.IsNull(result.ModelsAssemblyPath);
        Assert.IsNull(result.ModelBaseClass);
        Assert.IsNull(result.OtherModelsNamespace);
    }

    /// <summary>
    /// Checks that neither models nor a lookup class throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenNeitherModelsNorLookupIsGiven()
    {
        _args =
        [
            MapGeneratorArguments.ExtensionsNamespaceName, "Shop.Service",
            MapGeneratorArguments.OutputName, "Generated",
        ];

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that a name without a value throws.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenArgumentHasNoValue()
    {
        _args.Add(MapGeneratorArguments.PrefixName);

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that the same argument given twice throws.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenArgumentIsGivenTwice()
    {
        _args.AddRange([MapGeneratorArguments.SuffixName, "Table"]);

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that two explicit pairs for the same model throw.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenModelHasTwoPairs()
    {
        _args.AddRange(
        [
            MapGeneratorArguments.PairName, "Shop.Domain.Player=Shop.Database.SuperPlayer",
            MapGeneratorArguments.PairName, "Shop.Domain.Player=Shop.Database.OtherPlayer",
        ]);

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Checks that arguments without an output folder throw.
    /// </summary>
    [TestMethod]
    public void Parse_ShouldThrow_WhenOutputIsMissing()
    {
        _args =
        [
            MapGeneratorArguments.LookupName, "Mappers/ShopMapLookup.cs",
            MapGeneratorArguments.ExtensionsNamespaceName, "Shop.Service",
        ];

        _ = Assert.ThrowsExactly<MapGeneratorException>(ParseArguments);
    }

    /// <summary>
    /// Parses the arguments in the field _args.
    /// </summary>
    private MapGeneratorArguments ParseArguments() =>
        MapGeneratorArguments.Parse(_args);
}
