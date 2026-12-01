namespace FantasyInformator.State.Behaviors;

/// <summary>
/// The label of every activity an action starts, ending in a new GUID at each app start so nothing else uses it, and
/// kept out of the generic <see cref="TraceBehavior{TAction, TResponse}"/> so there's only one.
/// </summary>
internal static class ActionMarker
{
    public static readonly string Key = $"FantasyInformator.Action.{Guid.NewGuid()}";
}
