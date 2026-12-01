using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Spinners;

/// <summary>
/// A started spinner that ends when it's disposed.
/// </summary>
public sealed class SpinnerScope(ISender<ClientPipeline> sender, Guid spinnerId) : IAsyncDisposable
{
    /// <inheritdoc/>
    public async ValueTask DisposeAsync() =>
        await sender.Send(new SpinnerState.SpinnerEndAction(spinnerId), CancellationToken.None);
}
