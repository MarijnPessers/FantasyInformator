namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests <see cref="LookupClass"/>.
/// </summary>
[TestClass]
public class LookupClassTests
{
    private const string LookupSource = """
        using Shop.Domain;
        using ShopModels = Shop.Service.Models;

        namespace Shop.Service.Mappers;

        internal static class ShopMapLookup
        {
            public static OneWayMapper<ShopModels.Customer, Customer> Customer { get; } = new CustomerMapper();

            public static OneWayMapper<(ShopModels.Order Order, ShopModels.Customer? Buyer), Order> Order { get; } =
                new OrderMapper();
        }
        """;

    private string _source = null!;

    /// <summary>
    /// Sets the source to ShopMapLookup with the properties Customer and Order.
    /// </summary>
    [TestInitialize]
    public void Initialize() =>
        _source = LookupSource;

    /// <summary>
    /// Checks that the using directives and the full name of ShopMapLookup are read.
    /// </summary>
    [TestMethod]
    public void Read_ShouldReadUsingDirectivesAndFullName_WhenLookupClassIsGiven()
    {
        var result = ReadLookupClass();

        Assert.AreSequenceEqual(
            ["using Shop.Domain;", "using ShopModels = Shop.Service.Models;"], [.. result.UsingDirectives]);
        Assert.AreEqual("Shop.Service.Mappers.ShopMapLookup", result.FullName);
    }

    /// <summary>
    /// Checks that the property Customer gives the Map method from ShopModels.Customer, and the property Order the one
    /// from a tuple named after its elements, OrderBuyer.
    /// </summary>
    [TestMethod]
    public void Read_ShouldGiveMapMethodPerProperty_WhenPropertiesHoldOneWayMappers()
    {
        var result = ReadLookupClass();

        Assert.AreSequenceEqual(
            [
                new LookupMapMethod("ShopModels.Customer", "Customer", "Customer", "Customer"),
                new LookupMapMethod(
                    "(ShopModels.Order Order, ShopModels.Customer? Buyer)", "Order", "OrderBuyer", "Order"),
            ],
            [.. result.MapMethods]);
    }

    /// <summary>
    /// Checks that a property that holds a list instead of a OneWayMapper throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenPropertyHoldsNoOneWayMapper()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static List<string> Names { get; } = [];
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that a file with two classes throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenSourceHoldsTwoClasses()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
            }

            internal static class OtherMapLookup
            {
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that ShopModels.Customer and ArchiveModels.Customer as inputs throw a
    /// <see cref="MapGeneratorException"/>, because both would get CustomerMapExtensions.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenTwoInputsHaveTheSameName()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static OneWayMapper<ShopModels.Customer, Customer> Customer { get; } = new CustomerMapper();

                public static OneWayMapper<ArchiveModels.Customer, Customer> ArchivedCustomer { get; } =
                    new ArchivedCustomerMapper();
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that a class outside a namespace throws.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenClassIsOutsideNamespace()
    {
        _source = """
            internal static class ShopMapLookup
            {
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that two properties with the same input and the same model throw.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenTwoPropertiesMapSameInputIntoSameModel()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static OneWayMapper<ShopModels.Customer, Customer> Customer { get; } = new CustomerMapper();

                public static OneWayMapper<ShopModels.Customer, Customer> Buyer { get; } = new BuyerMapper();
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that a property that holds a string throws.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenPropertyTypeIsNotGeneric()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static string Name { get; } = "Shop";
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that an array as input throws.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenInputIsArray()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static OneWayMapper<ShopModels.Customer[], Customer> Customer { get; } = new CustomerMapper();
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(ReadLookupClass);
    }

    /// <summary>
    /// Checks that a OneWayMapper written with its namespace gives a Map method.
    /// </summary>
    [TestMethod]
    public void Read_ShouldGiveMapMethod_WhenOneWayMapperHasNamespace()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static Shop.Mappers.OneWayMapper<ShopModels.Customer, Customer> Customer { get; } =
                    new CustomerMapper();
            }
            """;

        var result = ReadLookupClass();

        Assert.AreSequenceEqual(
            [new LookupMapMethod("ShopModels.Customer", "Customer", "Customer", "Customer")], [.. result.MapMethods]);
    }

    /// <summary>
    /// Checks that a OneWayMapper written with global:: gives a Map method.
    /// </summary>
    [TestMethod]
    public void Read_ShouldGiveMapMethod_WhenOneWayMapperStartsWithGlobal()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static global::OneWayMapper<ShopModels.Customer, Customer> Customer { get; } =
                    new CustomerMapper();
            }
            """;

        var result = ReadLookupClass();

        Assert.AreSequenceEqual(
            [new LookupMapMethod("ShopModels.Customer", "Customer", "Customer", "Customer")], [.. result.MapMethods]);
    }

    /// <summary>
    /// Checks that a tuple without element names is named after its classes.
    /// </summary>
    [TestMethod]
    public void Read_ShouldNameInputAfterItsClasses_WhenTupleElementsHaveNoNames()
    {
        _source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static OneWayMapper<(global::Order, ShopModels.Customer?), Order> Order { get; } =
                    new OrderMapper();
            }
            """;

        var result = ReadLookupClass();

        Assert.AreEqual("OrderCustomer", result.MapMethods[0].InputName);
    }

    /// <summary>
    /// Reads the lookup class in the field _source.
    /// </summary>
    private LookupClass ReadLookupClass() =>
        LookupClass.Read(_source);
}
