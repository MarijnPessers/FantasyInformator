using AutoFixture;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Mappers.Support;

namespace FantasyInformator.Shared.Tests.Mappers.Support;

/// <summary>
/// Tests <see cref="Mapper{TModel, TOtherModel}"/>.
/// </summary>
[TestClass]
public sealed class MapperTests
{
    private const int ModelCount = 3;

    private Fixture _fixture = null!;
    private TestMapper _mapper = null!;

    /// <summary>
    /// Makes the mapper between the two test models.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _fixture = new Fixture();
        _mapper = new TestMapper();
    }

    /// <summary>
    /// Checks that a list of other models is copied into models in the same order.
    /// </summary>
    [TestMethod]
    public void Map_ShouldCopyEachOtherModel_WhenAListIsGiven()
    {
        var otherModels = _fixture.CreateMany<TestOtherModel>(ModelCount).ToList();

        var models = _mapper.Map(otherModels);

        Assert.AreSequenceEqual(
            otherModels.Select(otherModel => otherModel.OtherName).ToList(),
            [.. models.Select(model => model.Name)]);
    }

    /// <summary>
    /// Checks that an other model is copied into a model when its class is only known while the program runs.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnAModel_WhenTheObjectIsAnOtherModel()
    {
        var otherModel = _fixture.Create<TestOtherModel>();

        var copy = ((IMapper)_mapper).Map(otherModel, new TestMapContext());

        Assert.AreEqual(otherModel.OtherName, ((TestModel)copy).Name);
    }

    /// <summary>
    /// Checks that a model is copied into an other model when its class is only known while the program runs.
    /// </summary>
    [TestMethod]
    public void Map_ShouldReturnAnOtherModel_WhenTheObjectIsAModel()
    {
        var model = _fixture.Create<TestModel>();

        var copy = ((IMapper)_mapper).Map(model, new TestMapContext());

        Assert.AreEqual(model.Name, ((TestOtherModel)copy).OtherName);
    }

    /// <summary>
    /// Checks that a <see cref="MappingException"/> with the class is thrown when the mapper doesn't copy the object.
    /// </summary>
    [TestMethod]
    public void Map_ShouldThrowMappingException_WhenTheMapperDoesNotCopyTheObject()
    {
        var exception = Assert.ThrowsExactly<MappingException>(
            () => ((IMapper)_mapper).Map("TestText", new TestMapContext()));

        Assert.AreEqual(typeof(string), exception.SourceType);
    }

    /// <summary>
    /// Checks that the reversed mapper copies in both directions.
    /// </summary>
    [TestMethod]
    public void Reversed_ShouldCopyInBothDirections_WhenModelsAreGiven()
    {
        var model = _fixture.Create<TestModel>();
        var otherModel = _fixture.Create<TestOtherModel>();

        var otherModelCopy = _mapper.Reversed.Map(model);
        var modelCopy = _mapper.Reversed.Map(otherModel);

        Assert.AreEqual(model.Name, otherModelCopy.OtherName);
        Assert.AreEqual(otherModel.OtherName, modelCopy.Name);
    }

    /// <summary>
    /// A model with one field.
    /// </summary>
    private sealed class TestModel
    {
        public required string Name { get; init; }
    }

    /// <summary>
    /// The other model of <see cref="TestModel"/>.
    /// </summary>
    private sealed class TestOtherModel
    {
        public required string OtherName { get; init; }
    }

    /// <summary>
    /// Copies the name between both models.
    /// </summary>
    private sealed class TestMapper : Mapper<TestModel, TestOtherModel>
    {
        /// <inheritdoc/>
        protected override MapContext CreateContext() => new TestMapContext();

        /// <inheritdoc/>
        protected override TestModel Map(TestOtherModel source, MapContext context) =>
            new() { Name = source.OtherName };

        /// <inheritdoc/>
        protected override TestOtherModel Map(TestModel source, MapContext context) =>
            new() { OtherName = source.Name };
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
