using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Makes actions on the same state wait for each other, so simultaneous actions don't lose changes.
/// </summary>
public sealed class StateLockBehavior<TAction, TResponse>(IStore store) : IPipelineBehavior<TAction, TResponse>
    where TAction : IAction
{
    /// <inheritdoc/>
    public async Task<TResponse> Handle(
        TAction request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var stateType = FindStateType();
        _ = store.GetState(stateType);
        var semaphore = store.GetSemaphore(stateType)
            ?? throw new InvalidOperationException($"The store has no semaphore for {stateType.Name}.");

        await semaphore.WaitAsync(cancellationToken);

        try
        {
            return await next(cancellationToken);
        }
        finally
        {
            _ = semaphore.Release();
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
