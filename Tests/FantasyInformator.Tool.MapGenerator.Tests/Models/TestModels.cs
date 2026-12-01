namespace FantasyInformator.Tool.MapGenerator.Tests.Models;

/// <summary>
/// The model base of the test models.
/// </summary>
public class ModelBase
{
    public int Id { get; init; }
}

/// <summary>
/// A test model that derives from <see cref="ModelBase"/>.
/// </summary>
public class Player : ModelBase
{
    public required string Name { get; init; }
}

/// <summary>
/// An abstract test model that derives from <see cref="ModelBase"/>.
/// </summary>
public abstract class AbstractModel : ModelBase
{
    public abstract string Name { get; }
}
