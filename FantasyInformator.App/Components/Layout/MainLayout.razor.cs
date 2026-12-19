using FantasyInformator.App.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Enums;
using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The layout of every page, which wakes the database and shows the page once the database is awake, or the error page when the application is broken.
/// </summary>
public partial class MainLayout(ISender<ClientPipeline> sender, IStore store)
{
    private bool IsBroken => ApplicationState.IsBroken;

    private Notice? BreakingNotice => ApplicationState.BreakingNotice;

    private bool AppReady => DatabaseState.DatabaseWakeUpStatus == DatabaseWakeUpStatus.Awake;

    private ApplicationState ApplicationState => store.GetState<ApplicationState>();

    private DatabaseState DatabaseState => store.GetState<DatabaseState>();

    protected override async Task OnInitializedAsync()
    {
        await Task.Yield();
        await Task.FromException(new InvalidOperationException("Test front-end error."));
        await DatabaseWakeUpAsync();
    }

    private async Task DatabaseWakeUpAsync() =>
        await sender.Send(new DatabaseState.DatabaseWakeUpAction(Texts.ConnectingToDatabase), CancellationToken.None);
}
