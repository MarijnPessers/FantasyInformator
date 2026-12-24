using FantasyInformator.State.Store;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Components.Controls;

/// <summary>
/// The button that imports the season.
/// </summary>
public sealed partial class ImportSeasonButton(ISender<ClientPipeline> sender)
{
    /// <summary>
    /// Imports the season.
    /// </summary>
    private async Task ImportSeasonAsync() =>
        await sender.Send(new SeasonState.ImportSeasonAction(), CancellationToken.None);
}
