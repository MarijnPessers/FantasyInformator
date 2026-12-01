using FantasyInformator.State.Spinners;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Extensions;

/// <summary>
/// Starts spinners through the sender.
/// </summary>
public static class SenderSpinnerExtensions
{
    extension(ISender<ClientPipeline> sender)
    {
        /// <summary>
        /// Starts a spinner with <paramref name="message"/>, or the default text when it's null, and returns the
        /// <see cref="SpinnerScope"/> that ends it.
        /// </summary>
        public async Task<SpinnerScope> StartSpinnerAsync(string? message, CancellationToken cancellationToken)
        {
            var spinnerId = Guid.NewGuid();
            await sender.Send(new SpinnerState.SpinnerStartAction(spinnerId, message), cancellationToken);

            return new SpinnerScope(sender, spinnerId);
        }
    }
}
