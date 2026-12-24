using FantasyInformator.App.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Enums;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The layout of every page, which starts the application and shows the page once the database is awake, or the error page when the application is broken.
/// </summary>
public partial class MainLayout(ISender<ClientPipeline> sender, IStore store, NavigationManager navigationManager)
{
    private bool IsBroken => ApplicationState.IsBroken;

    private Notice? BreakingNotice => ApplicationState.BreakingNotice;

    private bool AppReady => DatabaseState.DatabaseWakeUpStatus == DatabaseWakeUpStatus.Awake;

    private Uri CurrentUri => new(navigationManager.Uri);

    private ApplicationState ApplicationState => store.GetState<ApplicationState>();

    private DatabaseState DatabaseState => store.GetState<DatabaseState>();

    protected override async Task OnInitializedAsync() =>
        await StartUpAsync();

    private async Task StartUpAsync() =>
        await sender.Send(new DatabaseState.StartUpAction(Texts.ConnectingToDatabase), CancellationToken.None);
}
