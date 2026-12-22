using System.Diagnostics;
using TimeWarp.Mediator;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Runs the handler of every action inside an activity named after the action, which starts a new trace unless another
/// action is running.
/// </summary>
public sealed class TraceBehavior<TAction, TResponse> : IPipelineBehavior<TAction, TResponse>
    where TAction : IAction
{
    /// <inheritdoc/>
    public async ValueTask<TResponse> Handle(
        TAction request,
        MessageHandlerDelegate<TAction, TResponse> next,
        CancellationToken cancellationToken)
    {
        // Drops an activity that isn't from an action, such as the Blazor connection's, so it doesn't become the parent.
        if (Activity.Current?.GetCustomProperty(ActionMarker.Key) is null)
        {
            Activity.Current = null;
        }

        using var activity = new Activity(typeof(TAction).Name);
        activity.SetCustomProperty(ActionMarker.Key, true);
        _ = activity.Start();

        return await next(request, cancellationToken);
    }
}
