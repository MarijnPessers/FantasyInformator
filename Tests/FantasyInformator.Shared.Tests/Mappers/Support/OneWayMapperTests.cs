using AutoFixture;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Shared.Tests.Mappers.Support;

/// <summary>
/// Tests <see cref="OneWayMapper{TInput, TModel}"/>.
/// </summary>
[TestClass]
public sealed class OneWayMapperTests
{
    private const int InputCount = 3;

    /// <summary>
    /// Checks that a list of texts is copied into models in the same order.
    /// </summary>
    [TestMethod]
    public void Map_ShouldCopyEachInput_WhenAListIsGiven()
    {
        var names = new Fixture().CreateMany<string>(InputCount).ToList();

        var models = new TestOneWayMapper().Map(names);

        Assert.AreSequenceEqual(names, [.. models.Select(model => model.Name)]);
    }

    /// <summary>
    /// A model with one field.
    /// </summary>
    private sealed class TestModel
    {
        public required string Name { get; init; }
    }

    /// <summary>
    /// Copies a text into the name of a model.
    /// </summary>
    private sealed class TestOneWayMapper : OneWayMapper<string, TestModel>
    {
        /// <inheritdoc/>
        protected override MapContext CreateContext() => new TestMapContext();

        /// <inheritdoc/>
        protected override TestModel Map(string input, MapContext context) =>
            new() { Name = input };
    }

    /// <summary>
    /// A context without navigation properties.
    /// </summary>
    private sealed class TestMapContext : MapContext
    {
        /// <inheritdoc/>
        protected override bool IsNavigationProperty(Type type) => false;
    }
}
