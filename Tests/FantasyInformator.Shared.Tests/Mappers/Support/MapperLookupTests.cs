using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Shared.Tests.Mappers.Support;

/// <summary>
/// Tests <see cref="MapperLookup"/> on two models with two mappers between them.
/// </summary>
[TestClass]
public sealed class MapperLookupTests
{
    /// <summary>
    /// Checks that a <see cref="MappingException"/> with both classes and the names of both mappers is thrown.
    /// </summary>
    [TestMethod]
    public void Find_ShouldThrowMappingExceptionWithMapperNames_WhenTwoMappersCopyBetweenTheModels()
    {
        var exception = Assert.ThrowsExactly<MappingException>(
            () => MapperLookup.Find<TestModel, TestOtherModel>(typeof(MapperLookupTests).Assembly));

        Assert.AreEqual(typeof(TestModel), exception.SourceType);
        Assert.AreEqual(typeof(TestOtherModel), exception.TargetType);
        Assert.Contains(nameof(TestFirstMapper), exception.Message);
        Assert.Contains(nameof(TestSecondMapper), exception.Message);
    }

    /// <summary>
    /// A model with one field.
    /// </summary>
    public sealed class TestModel
    {
        public required string Name { get; init; }
    }

    /// <summary>
    /// The other model of <see cref="TestModel"/>.
    /// </summary>
    public sealed class TestOtherModel
    {
        public required string Name { get; init; }
    }

    /// <summary>
    /// The base of both mappers, which are only searched for and never copy anything.
    /// </summary>
    public abstract class TestMapperBase : Mapper<TestModel, TestOtherModel>
    {
        /// <inheritdoc/>
        protected override MapContext CreateContext() => throw new NotSupportedException();

        /// <inheritdoc/>
        protected override TestModel Map(TestOtherModel source, MapContext context) =>
            throw new NotSupportedException();

        /// <inheritdoc/>
        protected override TestOtherModel Map(TestModel source, MapContext context) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// The first mapper between both models.
    /// </summary>
    public sealed class TestFirstMapper : TestMapperBase;

    /// <summary>
    /// The second mapper between both models.
    /// </summary>
    public sealed class TestSecondMapper : TestMapperBase;
}
