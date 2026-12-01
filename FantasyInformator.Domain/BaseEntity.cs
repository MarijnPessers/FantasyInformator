using FantasyInformator.Domain.Enums;

namespace FantasyInformator.Domain;

/// <summary>
/// The Id and tracking state of a model.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }

    public TrackingState State { get; set; } = TrackingState.New;
}
