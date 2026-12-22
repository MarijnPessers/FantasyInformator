namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests <see cref="GeneratedFiles"/>.
/// </summary>
[TestClass]
public class GeneratedFilesTests
{
    private const string ExtensionsNamespace = "Shop.Database";

    private MapMethod _mapMethod = null!;
    private LookupClass _lookupClass = null!;
    private static readonly string[] Expected = ["PlayerMapExtensions.g.cs", "MapExtensions.g.cs"];

    /// <summary>
    /// Makes the Map method from Player to PlayerDb, and a lookup class that maps Customer into Customer, and Order into
    /// Order and Invoice.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _mapMethod = new("Shop.Domain.Players.Player", "Shop.Database.Models.Players.PlayerDb");
        _lookupClass = new(
            ["using ShopModels = Shop.Service.Models;"],
            "Shop.Service.Mappers.ShopMapLookup",
            [
                new("ShopModels.Customer", "Customer", "Customer", "Customer"),
                new("ShopModels.Order", "Order", "Order", "Order"),
                new("ShopModels.Order", "Invoice", "Order", "Invoice"),
            ]);
    }

    /// <summary>
    /// Checks that the Map method from Player to PlayerDb gives PlayerMapExtensions.g.cs and MapExtensions.g.cs.
    /// </summary>
    [TestMethod]
    public void Create_ShouldGiveOneFilePerMapMethodAndOneGenericFile_WhenMapMethodIsGiven()
    {
        var result = GeneratedFiles.Create([_mapMethod], ExtensionsNamespace);

        Assert.AreSequenceEqual(
            Expected, [.. result.Keys], SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that PlayerMapExtensions.g.cs has a Map method for one Player and one for a list of them.
    /// </summary>
    [TestMethod]
    public void Create_ShouldWriteMapMethodsForOneSourceAndList_WhenMapMethodIsGiven()
    {
        var result = GeneratedFiles.Create([_mapMethod], ExtensionsNamespace)["PlayerMapExtensions.g.cs"];

        Assert.Contains("namespace Shop.Database;", result);
        Assert.Contains("internal static class PlayerMapExtensions", result);
        Assert.Contains(
            "global::Shop.Database.Models.Players.PlayerDb Map(this global::Shop.Domain.Players.Player source)",
            result);
        Assert.Contains(
            "this global::System.Collections.Generic.IEnumerable<global::Shop.Domain.Players.Player> sources",
            result);
    }

    /// <summary>
    /// Checks that PlayerMapExtensions.g.cs has a Map method for a list of players inside a running mapping.
    /// </summary>
    [TestMethod]
    public void Create_ShouldWriteMapMethodForListWithContext_WhenMapMethodIsGiven()
    {
        var result = GeneratedFiles.Create([_mapMethod], ExtensionsNamespace)["PlayerMapExtensions.g.cs"];

        Assert.Contains(
            "this global::System.Collections.Generic.IEnumerable<global::Shop.Domain.Players.Player> sources,",
            result);
        Assert.Contains("global::FantasyInformator.Shared.Mappers.Support.MapContext context) =>", result);
        Assert.Contains("Mapper.MapWithNavigationProperties(sources, context);", result);
    }

    /// <summary>
    /// Checks that MapExtensions.g.cs has the generic Map method that gives its copy through an out parameter.
    /// </summary>
    [TestMethod]
    public void Create_ShouldWriteGenericMapMethodWithOut_WhenMapMethodIsGiven()
    {
        var result = GeneratedFiles.Create([_mapMethod], ExtensionsNamespace)["MapExtensions.g.cs"];

        Assert.Contains("Map<TSource, TTarget>(this TSource source, out TTarget target)", result);
    }

    /// <summary>
    /// Checks that a lookup class with the inputs Customer and Order gives CustomerMapExtensions.g.cs and
    /// OrderMapExtensions.g.cs, and no MapExtensions.g.cs.
    /// </summary>
    [TestMethod]
    public void Create_ShouldGiveOneFilePerInput_WhenLookupClassIsGiven()
    {
        var result = GeneratedFiles.Create(_lookupClass, ExtensionsNamespace);

        Assert.AreSequenceEqual(
            ["CustomerMapExtensions.g.cs", "OrderMapExtensions.g.cs"], [.. result.Keys], SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Checks that Customer, the input of one model, gets a Map method that returns the model through the property
    /// Customer of the lookup class, with the using directives of the lookup class.
    /// </summary>
    [TestMethod]
    public void Create_ShouldWriteMapMethodThatReturnsModel_WhenInputHasOneModel()
    {
        var result = GeneratedFiles.Create(_lookupClass, ExtensionsNamespace)["CustomerMapExtensions.g.cs"];

        Assert.Contains("using ShopModels = Shop.Service.Models;", result);
        Assert.Contains("public static Customer Map(this ShopModels.Customer input) =>", result);
        Assert.Contains("global::Shop.Service.Mappers.ShopMapLookup.Customer.Map(input);", result);
    }

    /// <summary>
    /// Checks that Order, the input of the models Order and Invoice, only gets Map methods that give each model through
    /// out.
    /// </summary>
    [TestMethod]
    public void Create_ShouldWriteOnlyMapMethodsWithOut_WhenInputHasMoreModels()
    {
        var result = GeneratedFiles.Create(_lookupClass, ExtensionsNamespace)["OrderMapExtensions.g.cs"];

        Assert.Contains("public static void Map(this ShopModels.Order input, out Order model) =>", result);
        Assert.Contains("public static void Map(this ShopModels.Order input, out Invoice model) =>", result);
        Assert.DoesNotContain("public static Order Map(", result);
    }
}
