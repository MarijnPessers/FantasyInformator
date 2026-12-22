using System.Globalization;
using System.Text;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Resources;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.State.Behaviors;

/// <summary>
/// Pins a Critical notice for any exception that the handler of an action throws and nothing caught, so the Error page
/// shows it instead of Blazor stopping the connection.
/// </summary>
public sealed class UncaughtExceptionBehavior<TAction, TResponse>(ISender<ClientPipeline> sender)
    : IPipelineBehavior<TAction, TResponse>
    where TAction : IAction
{
    private static readonly CompositeFormat UncaughtExceptionFormat =
        CompositeFormat.Parse(Texts.UncaughtExceptionMessage);

    /// <inheritdoc/>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S2221:\"Exception\" should not be caught", Justification = "<Pending>")]
    public async ValueTask<TResponse> Handle(
        TAction request,
        MessageHandlerDelegate<TAction, TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next(request, cancellationToken);
        }

        // Lets an exception of the actions that pin the notice through, so a failing pin doesn't pin again forever.
        catch (Exception exception) when (request is not NoticeState.PinNoticeAction
            and not ApplicationState.MarkApplicationBrokenAction)
        {
            await sender.Send(
                new NoticeState.PinNoticeAction(new Notice(
                    NoticeLevel.Critical,
                    Texts.UncaughtExceptionHeader,
                    string.Format(
                        CultureInfo.CurrentCulture,
                        UncaughtExceptionFormat,
                        typeof(TAction).Name,
                        exception.GetType().FullName),
                    ShowToUser: true,
                    exception)),
                CancellationToken.None);

            return default!;
        }
    }
}
