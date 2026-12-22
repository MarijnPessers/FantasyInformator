using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Makes actions on the same state wait for each other, so simultaneous actions don't lose changes.
/// </summary>
public sealed class StateLockBehavior<TAction, TResponse>(StateLocks stateLocks) : IPipelineBehavior<TAction, TResponse>
    where TAction : IAction
{
    /// <inheritdoc/>
    public async ValueTask<TResponse> Handle(
        TAction request,
        MessageHandlerDelegate<TAction, TResponse> next,
        CancellationToken cancellationToken)
    {
        var stateLock = stateLocks.LockByStateType.GetOrAdd(FindStateType(), _ => new SemaphoreSlim(1, 1));

        await stateLock.WaitAsync(cancellationToken);

        try
        {
            return await next(request, cancellationToken);
        }
        finally
        {
            _ = stateLock.Release();
        }
    }

    private static Type FindStateType()
    {
        var type = typeof(TAction).DeclaringType;

        while (type is not null && !typeof(IState).IsAssignableFrom(type))
        {
            type = type.DeclaringType;
        }

        return type ?? throw new InvalidOperationException($"{typeof(TAction).Name} is not nested in a state.");
    }
}
