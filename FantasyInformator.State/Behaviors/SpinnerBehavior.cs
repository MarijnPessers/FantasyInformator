using FantasyInformator.State.Abstractions;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Shows a spinner while the handler of an <see cref="ISpinnerAction"/> runs, and ends it when the handler throws too.
/// </summary>
public sealed class SpinnerBehavior<TAction, TResponse>(ISender<ClientPipeline> sender)
    : IPipelineBehavior<TAction, TResponse>
    where TAction : IAction
{
    /// <inheritdoc/>
    public async ValueTask<TResponse> Handle(
        TAction request,
        MessageHandlerDelegate<TAction, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ISpinnerAction spinnerAction)
        {
            return await next(request, cancellationToken);
        }

        var spinnerId = Guid.NewGuid();
        await sender.Send(
            new SpinnerState.SpinnerStartAction(spinnerId, spinnerAction.SpinnerMessage),
            cancellationToken);

        try
        {
            return await next(request, cancellationToken);
        }
        finally
        {
            await sender.Send(new SpinnerState.SpinnerEndAction(spinnerId), CancellationToken.None);
        }
    }
}
