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

    /// <summary>
    /// Checks that the using directives and the full name of ShopMapLookup are read.
    /// </summary>
    [TestMethod]
    public void Read_ShouldReadUsingDirectivesAndFullName_WhenLookupClassIsGiven()
    {
        var result = LookupClass.Read(LookupSource);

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
        var result = LookupClass.Read(LookupSource);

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
        const string source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static List<string> Names { get; } = [];
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(() => LookupClass.Read(source));
    }

    /// <summary>
    /// Checks that a file with two classes throws a <see cref="MapGeneratorException"/>.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenSourceHoldsTwoClasses()
    {
        const string source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
            }

            internal static class OtherMapLookup
            {
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(() => LookupClass.Read(source));
    }

    /// <summary>
    /// Checks that ShopModels.Customer and ArchiveModels.Customer as inputs throw a
    /// <see cref="MapGeneratorException"/>, because both would get CustomerMapExtensions.
    /// </summary>
    [TestMethod]
    public void Read_ShouldThrow_WhenTwoInputsHaveTheSameName()
    {
        const string source = """
            namespace Shop.Service.Mappers;

            internal static class ShopMapLookup
            {
                public static OneWayMapper<ShopModels.Customer, Customer> Customer { get; } = new CustomerMapper();

                public static OneWayMapper<ArchiveModels.Customer, Customer> ArchivedCustomer { get; } =
                    new ArchivedCustomerMapper();
            }
            """;

        _ = Assert.ThrowsExactly<MapGeneratorException>(() => LookupClass.Read(source));
    }
}
